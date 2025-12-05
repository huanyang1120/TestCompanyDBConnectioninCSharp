
namespace ProjectTestCompanyDBConnection
{
	sealed class globals_Renamed
	{
		
		public static void InitializeCompany ()
		{
			
			// Initialize the Company Object.
			// Create a new company object
			oCompany = new SAPbobsCOM.Company();
			
			// Set the mandatory properties for the connection to the database.
			// here I bring only 2 of the 5 mandatory fields.
			// To use a remote Db Server enter his name instead of the string "(local)"
			// This string is used to work on a DB installed on your local machine
			// the other mandatory fields are CompanyDB, UserName and Password
			// I am setting those fields in the ChooseCompany Form
			
			//oCompany.Server = "(local)";
			//oCompany.SLDServer = "iZ7y4gbss1x67fZ:40000";
			//oCompany.language = SAPbobsCOM.BoSuppLangs.ln_English;
			
			// Use Windows authentication for database server.
			// True for NT server authentication,
			// False for database server authentication.
			//oCompany.UseTrusted = true;
			
		}
		
		public static SAPbobsCOM.Company oCompany;
		
		public static string sErrMsg = null;
		public static int lErrCode = 0;
		public static int lRetCode;
			
	}
}
