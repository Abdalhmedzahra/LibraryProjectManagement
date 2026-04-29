using Domain;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Authorization
{
    public static class Permissions
    {
        public static class Dashboard
        {
            public const string View = "Dashboard.View";
        }

        public static class Users
        {
            public const string View = "Users.View";
            public const string Create = "Users.Create";
            public const string Edit = "Users.Edit";
            public const string ToggleActive = "Users.ToggleActive";
        }

        public static class UserRoles
        {
            public const string Manage = "UserRoles.Manage";
        }

        public static class Books
        {
            public const string View = "Books.View";
            public const string Create = "Books.Create";
            public const string Edit = "Books.Edit";
            public const string Delete = "Books.Delete";
        }

        public static class Members
        {
            public const string View = "Members.View";
            public const string Create = "Members.Create";
            public const string Edit = "Members.Edit";
            public const string Delete = "Members.Delete";
        }

        public static class Loans
        {
            public const string View = "Loans.View";
            public const string Create = "Loans.Create";
            public const string Edit = "Loans.Edit";
            public const string Return = "Loans.Return";

        }


        public static class Reports
        {
            public const string View = "Reports.View";
            public const string ExportExcel = "Reports.ExportExcel";
            public const string ExportPdf = "Reports.ExportPdf";
        }
    }
}
    
