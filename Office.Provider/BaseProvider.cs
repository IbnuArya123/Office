using System.Globalization;
using Microsoft.IdentityModel.Tokens;
using Office.DataAccess.Models;
using Office.DTO.Employee;

namespace Office.Provider
{
    public abstract class BaseProvider {

        protected const double _rowPerPage = 10;

        protected static int GetTotalPages(int totalData) { 
            double result = (double)totalData / _rowPerPage;
            return (int)Math.Ceiling(result);
        }

        protected static int GetSkip(int page){
            return (page - 1) * (int)_rowPerPage;
        }

        //Convert date database ke date Indonesia
        public static string ToIndoDate(DateTime? date) {
            if (date != null) {
                var indonesia = CultureInfo.GetCultureInfo("id-ID");
                return ((DateTime)date).ToString("dd-MM-yyyy", indonesia);
            }
            return null;
        }

        public static string ToIndoTime(TimeSpan? time) {
            if (time != null) {
                var indonesia = CultureInfo.GetCultureInfo("id-ID");
                return ((TimeSpan)time).ToString(@"hh\:mm\:ss");
            }
            return null;
        }

        //Convert date dan timespan input ke database
        protected static DateTime HTMLDateToDatabase(string date) {
            return DateTime.Parse(date);
        }

        protected static TimeSpan HTMLTimeToDatabase(string time) {
            return TimeSpan.Parse(time);
        }

        protected static string GetEmployeeID(string username, string title, int count) {
            if (title == "MNG") {
                return ($"EMP{username.Substring(0, 3)}MNG{count + 1}");
            } else if (title == "STF") {
                return ($"EMP{username.Substring(0, 3)}STF{count + 1}");
            } else
            return $"EMP{username.Substring(0, 3)}PRT{count+1}";
        }

        protected static string GetEmployeeLevel(EmployeeLevel empLevel) {
            switch (empLevel) {
                case EmployeeLevel.MNG:
                    return "Manager";
                case EmployeeLevel.STF:
                    return "Staff";
                case EmployeeLevel.PRT:
                    return "Part-Time";
                default:
                    return "Harap pilih level pegawai ini";
            }
        }

        protected static int GetEmployeeAge(DateTime birthDate) {
            return DateTime.Now.Year - birthDate.Year;
        }

        protected static string GetFullName(string firstName, string? middleName, string lastName) {
            if (middleName.IsNullOrEmpty()) {
                return firstName + " " + lastName;
            } else
            return firstName + " " + middleName + " " + lastName;
        }

        protected static string GetGenericPassword(string employeeType) {
            if (employeeType == "Admin") {
                return "Admin123";
            } else if (employeeType == "Manager") {
                return "Manager123";
            } else if (employeeType == "Staff") {
                return "Staff123";
            } else {
                return "PartTimer123";
            }
        }

        protected static string GetTaskId(string taskName, int count) {
            return $"T{string.Concat(taskName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(tN => tN[0])).ToUpper()}" +
                $"{DateTime.Now.ToString("ddMMYYYY")}{count + 1}";
        }

        protected static string GetAttendanceId(string firstname) {
            var indonesia = CultureInfo.GetCultureInfo("id-ID");
            return $"ATD{firstname.Substring(0, 3).ToUpper()}{DateTime.Now.ToString("ddMMYY", indonesia)}";
        }

        protected static string GetWorkDuration(TimeSpan? signIn, TimeSpan? signOff) {
            if (!signIn.HasValue || !signOff.HasValue) {
                return "-";
            }
            TimeSpan duration = signOff.Value - signIn.Value;
            if (duration.Ticks < 0) {
                return "0 jam 0 menit";
            }
            return $"{duration.Hours} Jam {duration.Minutes} Menit";
        }
    }
}
