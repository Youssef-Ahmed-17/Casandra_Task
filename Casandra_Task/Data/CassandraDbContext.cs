using Cassandra;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace Casandra_Task.Data
{
    internal class CassandraDbContext
    {
        private readonly ICluster _cluster;

        public ISession Session { get; }

        public CassandraDbContext()
        {
            // 1. Create Cluster
            _cluster = Cluster.Builder()
                .AddContactPoint("127.0.0.1")
                .Build();

            // 2. Connect to Cassandra
            var setupSession = _cluster.Connect();

            // 3. Create Keyspace
            setupSession.Execute(@"
                CREATE KEYSPACE IF NOT EXISTS university
                WITH REPLICATION = {
                    'class': 'SimpleStrategy',
                    'replication_factor': 1
                };
            ");

            // 4. Connect to Keyspace
            Session = _cluster.Connect("university");

            // 5. Create Table
            Session.Execute(@"
                CREATE TABLE IF NOT EXISTS Students
                (
                    department text,
                    semester text,
                    student_id int,
                    name text,
                    age int,
                    grade double,

                    PRIMARY KEY (
                        (department, semester),
                        student_id
                    )
                );
            ");
        }

        public void Close()
        {
            Session.Dispose();
            _cluster.Dispose();
        }
    }
}

