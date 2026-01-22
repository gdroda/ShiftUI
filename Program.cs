using Microsoft.VisualBasic;
using System.Globalization;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace ShiftUI
{
    internal class ShiftUI
    {
        private static readonly HttpClient _httpclient = new();
        private static readonly string baseURL = "https://localhost:7263";

        static async Task Main(string[] args)
        {
            try
            {
                await MainMenu();
            }
            finally
            {
                _httpclient.Dispose();
            }
            
        }

        private async static Task CreateShift(HttpClient client)
        {
            Console.Clear();
            Console.WriteLine("Format example: 10/05/2020 10:45");
            Console.Write("Add shift start date and time: ");
            //Validate start date-time
            string? _shiftStart = await ValidateShiftDate(Console.ReadLine());
            if (_shiftStart == null)
            {
                Console.WriteLine("Invalid format, please try again.");
                await EnterToReturn();
                return;
            }

            //Validate end date-time
            Console.Write("\nAdd shift end date and time: ");
            string? _shiftEnd = await ValidateShiftDate(Console.ReadLine());
            if (_shiftEnd == null)
            {
                Console.WriteLine("Invalid format, please try again.");
                await EnterToReturn();
                return;
            }

            var shiftStartParsed = DateTime.Parse(_shiftStart);
            var shiftEndParsed = DateTime.Parse(_shiftEnd);

            //Calculate duration
            var duration = (int)shiftEndParsed.Subtract(shiftStartParsed).TotalMinutes;
            if (duration < 0)
            {
                Console.WriteLine("Shift end date is before shift start date, please try again.");
                await EnterToReturn();
                return;
            }

            ShiftPost input = new(ShiftStart: shiftStartParsed, ShiftEnd: shiftEndParsed, ShiftDuration: duration);
            //Send POST
            try
            {
                var response = await client.PostAsJsonAsync<ShiftPost>($"{baseURL}/api/Shifts", input);
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Shift was logged successfully.");
                    await EnterToReturn();
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Connection error: {ex}");
            }

        }


        private async static Task<string?> ValidateShiftDate(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }

            if (DateTime.TryParse(input, out DateTime result))
            {
                return result.ToString("yyyy-MM-dd\"T\"HH:mm");
            }
            else return null;
        }


        private async static Task<List<Shift>> GetShifts(HttpClient client)
        {
            try
            {
                var shiftsList = await client.GetFromJsonAsync<List<Shift>>($"{baseURL}/api/Shifts");
                return shiftsList ?? new();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Connection error: {ex}");
                await EnterToReturn();
                return new();
            }
            catch
            {
                Console.ReadLine();
                return new();
            }
        }

        private async static Task<Shift?> GetShiftsByID(HttpClient client, int id)
        {
            try
            {
                var shiftsIdList = await client.GetFromJsonAsync<Shift>($"{baseURL}/api/Shifts/{id}");
                return shiftsIdList;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Connection error: {ex}");
                await EnterToReturn();
                return null;
            }
            catch
            {
                Console.ReadLine();
                return null;
            }
        }


        private async static Task PrintShifts(List<Shift> shiftList)
        {
            Console.Clear();
            foreach(Shift shift in shiftList)
            {
                var hours = (shift.ShiftDuration / 60).ToString("00");
                var mins = (shift.ShiftDuration % 60).ToString("00");
                Console.WriteLine($"{shift.Id}\t{shift.ShiftStart}\t{shift.ShiftEnd}\t{hours}h {mins}m");
            }
            await EnterToReturn();
        }


        private async static Task MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Get Shifts");
                Console.WriteLine("2. Get Shift by ID");
                Console.WriteLine("3. Create Shift");
                Console.WriteLine("4. Exit");
                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        var shiftList = await GetShifts(_httpclient);
                        if (shiftList.Count != 0) await PrintShifts(shiftList);
                        break;
                    case "2":
                        Console.Write("\nEnter ID: ");
                        string? id = Console.ReadLine();
                        if (int.TryParse(id, out int validId) && validId > 0)
                        {
                            var shiftListID = await GetShiftsByID(_httpclient, validId);
                            if (shiftListID != null) await PrintShifts(new List<Shift> { shiftListID });
                        }
                        else
                        {
                            Console.WriteLine("Not valid ID");
                            Console.WriteLine("\nPress ENTER to return");
                            Console.ReadLine();
                            continue;
                        }
                            break;
                    case "3":
                        await CreateShift(_httpclient);
                        break;
                    case "4":
                        return;
                    default:
                        continue;
                }
            }   
        }

        private async static Task EnterToReturn()
        {
            Console.WriteLine("\nPress ENTER to return");
            Console.ReadLine();
        }
    }
}