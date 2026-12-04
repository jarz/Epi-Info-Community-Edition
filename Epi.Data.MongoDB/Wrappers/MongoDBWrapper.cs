using System;
using System.Collections.Generic;
using System.Linq;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data;
using System.Threading.Tasks;

namespace Epi.Data.MongoDB.Wrappers
{
    public class MongoDBWrapper
    {
        private string host;
        private int port;
        private string databaseName;
        private string userName;
        private string password;
        private string connectionString;
        private readonly TimeZoneInfo readTimeZone = TimeZoneInfo.Local;

        private MongoDBWrapper()
        {

        }

        public MongoDBWrapper(string connectionString)
        {
            if (connectionString.Contains("~"))
            {
                string[] splits = connectionString.Split('~');
                this.connectionString = connectionString.Substring(0, connectionString.IndexOf("~" + splits[splits.Length - 1]));
                this.databaseName = splits[splits.Length - 1];
            }
            else
            {
                this.connectionString = connectionString;
            }
        }

        // Reads stored dates as a machine in readTimeZone would; production code always uses the local time zone.
        internal MongoDBWrapper(string connectionString, TimeZoneInfo readTimeZone) : this(connectionString)
        {
            this.readTimeZone = readTimeZone;
        }

        public MongoDBWrapper(string host, string database) : this(host, 27017, database)
        {

        }

        public MongoDBWrapper(string host, int port, string database)
        {
            this.host = host;
            this.databaseName = database;
            this.port = port;

            this.connectionString = "mongodb://" + userName + password + host + ":" + port;
        }

        public MongoDBWrapper(string host, string database, string userName, string password) : this(host, 27017, database, userName, password)
        {

        }

        public MongoDBWrapper(string host, int port, string database, string userName, string password) : this(host, port, database)
        {
            this.userName = userName;
            this.password = ":" + password + "@";

            this.connectionString = "mongodb://" + userName + password + host + ":" + port;
        }

        public bool TestConnection()
        {
            try
            {
                var client = new MongoClient(connectionString);
                var names = client.ListDatabaseNames();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<string> GetTableNames()
        {
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            return database.ListCollectionNames().ToList();
        }

        public List<string> GetDatabaseNames()
        {
            try
            {
                var client = new MongoClient(connectionString);
                return client.ListDatabaseNames().ToList();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public void CreateCollection(string collectionName)
        {
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            database.CreateCollection(collectionName);
        }

        public void Insert(BsonDocument document, string collectionName)
        {
            var client = new MongoClient(connectionString);
            if (!client.Settings.WriteConcern.IsAcknowledged)
            {
                throw new InvalidOperationException("MongoDB bulk exports require acknowledged writes.");
            }
            var database = client.GetDatabase(databaseName);
            var collection = database.GetCollection<BsonDocument>(collectionName);
            collection.InsertOne(document);
        }

        public void DeleteCollection(string collectionName)
        {
            var client = new MongoClient(connectionString);
            if (!client.Settings.WriteConcern.IsAcknowledged)
            {
                throw new InvalidOperationException("MongoDB collection deletion requires acknowledged writes.");
            }
            var database = client.GetDatabase(databaseName);
            database.DropCollection(collectionName);
        }

        public async Task<DataTable> GetDataTableAsync(string collectionName)
        {
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);

            var collection = database.GetCollection<BsonDocument>(collectionName);
            DataTable dt = new DataTable(collectionName);

            await collection.Find(new BsonDocument())
                .ForEachAsync((document) =>
                {
                    dt = GetDataTableFromBson(dt, document);
                });

            return dt;
        }

        public DataTable GetFirstDataRow(string collectionName)
        {
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);

            var collection = database.GetCollection<BsonDocument>(collectionName);
            DataTable dt = new DataTable(collectionName);

            return GetDataTableFromBson(dt, collection.Find(new BsonDocument()).FirstAsync().Result);
        }

        public async Task<long> GetCollectionSize(string collectionName)
        {
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);

            var collection = database.GetCollection<BsonDocument>(collectionName);

            return await collection.CountDocumentsAsync(new BsonDocument());
        }

        internal DataTable GetDataTableFromBson(DataTable dt, BsonDocument doc)
        {
            AddColumns(dt, doc, "");

            DataRow dr = dt.NewRow();
            SetValue(dr, doc, "");
            dt.Rows.Add(dr);

            return dt;
        }

        private void SetValue(DataRow dr, BsonDocument doc, string prefix)
        {
            foreach (BsonElement elm in doc.Elements)
            {
                if (elm.Value.IsBsonDocument)
                {
                    SetValue(dr, elm.Value.AsBsonDocument, prefix + elm.Name + "_");
                }
                else if (elm.Value.IsBsonArray)
                {
                    BsonArray array = elm.Value.AsBsonArray;

                    for (int x = 0; x < array.Count; x++)
                    {
                        if (array[x].IsBsonDocument)
                        {
                            SetValue(dr, array[x].AsBsonDocument, prefix + elm.Name + "_" + x + "_");
                        }
                        else
                        {
                            if (!array[x].IsBsonNull)
                                dr[prefix + elm.Name + "_" + x] = ToDataValue(array[x]);
                        }
                    }
                }
                else
                {
                    if (!elm.Value.IsBsonNull)
                        dr[prefix + elm.Name] = ToDataValue(elm.Value);
                }
            }
        }

        // BSON dates are UTC instants. InsertBulkRows stores local wall-clock values converted to UTC, so show them in local time.
        private object ToDataValue(BsonValue value)
        {
            if (value.IsValidDateTime)
            {
                return TimeZoneInfo.ConvertTimeFromUtc(value.ToUniversalTime(), readTimeZone);
            }

            return value;
        }

        private void AddColumns(DataTable dt, BsonDocument doc, string prefix)
        {
            foreach (BsonElement elm in doc.Elements)
            {
                if (elm.Value.IsBsonDocument)
                {
                    AddColumns(dt, elm.Value.AsBsonDocument, prefix + elm.Name + "_");
                }
                else if (elm.Value.IsBsonArray)
                {
                    BsonArray array = elm.Value.AsBsonArray;

                    for (int x = 0; x < array.Count; x++)
                    {
                        if (array[x].IsBsonDocument)
                        {
                            AddColumns(dt, array[x].AsBsonDocument, prefix + elm.Name + "_" + x + "_");
                        }
                        else
                        {
                            if (!dt.Columns.Contains(prefix + elm.Name + "_" + x))
                            {
                                dt.Columns.Add(new DataColumn(prefix + elm.Name + "_" + x, GetDataType(array[x])));
                            }
                        }
                    }
                }
                else
                {
                    if (!dt.Columns.Contains(prefix + elm.Name))
                    {
                        dt.Columns.Add(new DataColumn(prefix + elm.Name, GetDataType(elm.Value)));
                    }
                }
            }
        }

        private Type GetDataType(BsonValue val)
        {
            if (val.IsBsonDateTime)
                return typeof(System.DateTime);
            else if (val.IsValidDateTime)
                return typeof(System.DateTime);
            else if (val.IsDouble)
                return typeof(double);
            else if (val.IsInt32)
                return typeof(int);
            else if (val.IsInt64)
                return typeof(long);
            else
                return typeof(string);
        }
    }
}
