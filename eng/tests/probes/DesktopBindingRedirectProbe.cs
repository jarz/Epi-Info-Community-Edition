using System;
using System.Data;
using System.IO;
using System.Reflection;
using System.Xml;

class DesktopBindingRedirectProbe
{
    static int Main(string[] args)
    {
        if (args.Length == 3 && args[0] == "--run")
        {
            AppDomainSetup setup = new AppDomainSetup();
            setup.ApplicationBase = Path.GetFullPath(args[1]);
            setup.ConfigurationFile = Path.GetFullPath(args[2]);
            AppDomain domain = AppDomain.CreateDomain(Path.GetFileName(args[2]), null, setup);
            try
            {
                return domain.ExecuteAssembly(Assembly.GetExecutingAssembly().Location,
                    new[] { "--redirects", Path.GetFullPath(args[2]) });
            }
            finally { AppDomain.Unload(domain); }
        }
        if (args.Length == 3 && args[0] == "--sqlite-run")
        {
            AppDomainSetup setup = new AppDomainSetup();
            setup.ApplicationBase = Path.GetFullPath(args[1]);
            setup.ConfigurationFile = Path.GetFullPath(args[2]);
            AppDomain domain = AppDomain.CreateDomain("sqlite", null, setup);
            try
            {
                return domain.ExecuteAssembly(Assembly.GetExecutingAssembly().Location,
                    new[] { "--sqlite", Path.GetFullPath(args[1]) });
            }
            finally { AppDomain.Unload(domain); }
        }
        if (args.Length == 2 && args[0] == "--redirects") return CheckRedirects(args[1]);
        if (args.Length == 2 && args[0] == "--sqlite") return CheckSqlite(args[1]);
        Console.Error.WriteLine("Expected --run <output-directory> <config> or --sqlite-run <output-directory> <config>.");
        return 2;
    }

    static int CheckRedirects(string config)
    {
        XmlDocument document = new XmlDocument();
        document.Load(config);
        int failures = 0;
        int redirects = 0;

        foreach (XmlElement dependency in document.SelectNodes("//*[local-name()='dependentAssembly']"))
        {
            XmlElement identity = (XmlElement)dependency.SelectSingleNode("*[local-name()='assemblyIdentity']");
            XmlElement redirect = (XmlElement)dependency.SelectSingleNode("*[local-name()='bindingRedirect']");
            if (identity == null || redirect == null) continue;

            string oldVersion = redirect.GetAttribute("oldVersion").Split('-')[0];
            string culture = identity.GetAttribute("culture");
            string token = identity.GetAttribute("publicKeyToken");
            string requested = identity.GetAttribute("name") + ", Version=" + oldVersion
                + ", Culture=" + (culture.Length == 0 ? "neutral" : culture)
                + ", PublicKeyToken=" + (token.Length == 0 ? "null" : token);
            redirects++;

            try
            {
                Assembly loaded = Assembly.Load(requested);
                Version expected = new Version(redirect.GetAttribute("newVersion"));
                if (loaded.GetName().Version != expected)
                {
                    failures++;
                    Console.WriteLine("FAIL {0}: expected {1}, loaded {2}", identity.GetAttribute("name"), expected, loaded.GetName().Version);
                }
            }
            catch (Exception exception)
            {
                failures++;
                Console.WriteLine("FAIL {0}: {1}: {2}", identity.GetAttribute("name"), exception.GetType().Name, exception.Message);
            }
        }

        Console.WriteLine("{0}: redirects={1}, resolved={2}, failures={3}",
            Path.GetFileName(config), redirects, redirects - failures, failures);
        return failures == 0 ? 0 : 1;
    }

    static int CheckSqlite(string outputDirectory)
    {
        try
        {
            Assembly sqlite = Assembly.LoadFrom(Path.Combine(outputDirectory, "System.Data.SQLite.dll"));
            Type connectionType = sqlite.GetType("System.Data.SQLite.SQLiteConnection", true);
            using (IDbConnection connection = (IDbConnection)Activator.CreateInstance(connectionType, "Data Source=:memory:"))
            {
                connection.Open();
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = "create table t(x text); insert into t values ('round-trip'); select sqlite_version() || ' ' || (select x from t)";
                    Console.WriteLine("SQLite {0} x86 native interop: {1}", sqlite.GetName().Version, command.ExecuteScalar());
                }
            }
            return 0;
        }
        catch (Exception exception)
        {
            Console.WriteLine("FAIL SQLite: " + exception);
            return 1;
        }
    }
}
