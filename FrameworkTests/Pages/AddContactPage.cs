using System.ComponentModel.DataAnnotations;
using FrameworkTests.Utils;
using Microsoft.Playwright;

namespace FrameworkTests.Pages
{
    public class AddContactPage
    {
    private readonly IPage _page;

    private readonly ElementHelpers _helpers;

    public AddContactPage(IPage page)
        {
            _page = page;
        }
    
        //LOCATOS
        private  string firstname => "#firstName";
        private string lastname => "#lastName";
        private string dob => "#birthdate";
        private string email => "#email";
        private string phone => "#phone";
        private string straddrd1 => "#street1";
        private string straddrd2 => "#street2";
        private string city => "#city";
        private string stateofprovince => "#stateProvince";
        private string postalcode => "#postalCode";
        private string country => "#country";
        private string sbmtbtn => "#submit";
        private string cancelbtn => "#cancel";
        private string logoutbtn => "#logout";



        public async Task FirstName(String firstName)
        {
            await WaitHelpers.Safetype(_page,firstname,firstName);
        }

        public async Task LastName(String lastName)
        {
            await WaitHelpers.Safetype(_page,lastname,lastName);
        }
        public async Task DateOfBirth(String dateofbirth)
        {
            await WaitHelpers.Safetype(_page,dob,dateofbirth);

        }
        public async Task FillEmail(String Email)
        {
            await WaitHelpers.Safetype(_page,email,Email);
        }    
        public async Task PhoneNumber(String Phone)
        {
            await WaitHelpers.Safetype(_page,phone,Phone);
        }
        public async Task StreetAddress1(String StrAddr1)
        {
            await WaitHelpers.Safetype(_page,straddrd1,StrAddr1);
        }

         public async Task StreetAddress2(String StrAddr2)
        {
            await WaitHelpers.Safetype(_page,straddrd2,StrAddr2);
        }
         public async Task FillCity(String City)
        {
            await WaitHelpers.Safetype(_page,city,City);
        }
         public async Task Stateofprovince(String StateOfProvince)
        {
            await WaitHelpers.Safetype(_page,stateofprovince,StateOfProvince);
        }

         public async Task Postalcode(String PostalCode)
        {
            await WaitHelpers.Safetype(_page,postalcode,PostalCode);
        }
        
         public async Task FillCountry(String Country)
        {await WaitHelpers.Safetype(_page,country,Country);
        }
         public async Task SubmitButton()
        {await WaitHelpers.SafeClick(_page,sbmtbtn);
        }
        
         public async Task CancelButton()
        {await WaitHelpers.SafeClick(_page,cancelbtn);
        }
         public async Task LogOutButton()
        {await WaitHelpers.SafeClick(_page,logoutbtn);
        }

        public async Task Addcontactflow(string firstName,string lastName,string dateofbirth,string Email,string Phone,string StrAddr1,string StrAddr2,string City,string StateOfProvince,string PostalCode,string Country)
        {
             await FirstName(firstName);
             await LastName(lastName);
             await  DateOfBirth(dateofbirth);
             await FillEmail(Email);
             await PhoneNumber(Phone);
             await StreetAddress1(StrAddr1);
             await StreetAddress2(StrAddr2);
             await FillCity(City);
             await Stateofprovince(StateOfProvince);
             await Postalcode(PostalCode);
             await FillCountry(Country);
             await SubmitButton();
        }
        

        

        

        
        

        


    }
}