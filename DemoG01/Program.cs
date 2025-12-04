using DemoG01.DatabaseContext;

namespace DemoG01
{
    internal class Program
    {
        static void Main(string[] args)
        {
          using   CompanyDbContext dbcontext = new CompanyDbContext();//open connection with db 

   //         try
   //         {
   //             //do operation
   //         }
   //         finally
   //         {
   //             dbcontext.Dispose();//close connection with db
			//}

		}
    }
}
