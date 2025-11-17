using studentBoilerplate.Debugging;

namespace studentBoilerplate
{
    public class studentBoilerplateConsts
    {
        public const string LocalizationSourceName = "studentBoilerplate";

        public const string ConnectionStringName = "Default";

        public const bool MultiTenancyEnabled = true;


        /// <summary>
        /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
        /// </summary>
        public static readonly string DefaultPassPhrase =
            DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "988b7dd311bb46928b561f662970a016";
    }
}
