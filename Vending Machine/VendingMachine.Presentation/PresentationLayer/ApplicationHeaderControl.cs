using System;
using System.Reflection;

namespace VendingMachine.Presentation.PresentationLayer
{
    internal class ApplicationHeaderControl : DisplayBase
    {
        private readonly string applicationName;
        private readonly string applicationVersion;

        public ApplicationHeaderControl()
        {
            Assembly assembly = Assembly.GetEntryAssembly()
                ?? Assembly.GetExecutingAssembly();

            AssemblyProductAttribute? productAttribute =
                assembly.GetCustomAttribute<AssemblyProductAttribute>();

            applicationName = productAttribute?.Product ?? "VendingMachine";

            Version version = assembly.GetName().Version
                ?? new Version(1, 0, 0, 0);

            applicationVersion = version.ToString(2);
        }

        public void Display()
        {
            Console.WriteLine("{0} {1}", applicationName, applicationVersion);
            Console.WriteLine(new string('=', 79));
        }
    }
}