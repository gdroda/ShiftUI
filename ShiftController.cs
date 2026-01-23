using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace ShiftUI
{
    internal class ShiftController
    {
        private readonly ShiftService _service;

        public ShiftController(ShiftService service)
        {
            _service = service;
        }

        public async Task MainMenu()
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
                        var shiftList = await SafeCall(() => _service.GetAllShifts());
                        if (shiftList?.Count != 0) await PrintShifts(shiftList);
                        break;
                    case "2":
                        Console.Write("\nEnter ID: ");
                        string? id = Console.ReadLine();
                        if (int.TryParse(id, out int validId) && validId > 0)
                        {
                            var shiftListID = await SafeCall(() => _service.GetShiftsByID(validId));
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
                        await CreateShift();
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

        private async Task CreateShift()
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

            ShiftPost post = new(ShiftStart: shiftStartParsed, ShiftEnd: shiftEndParsed, ShiftDuration: duration);
            //Send POST
            try
            {
                var ok = await _service.CreateShift(post);
                if (ok) Console.WriteLine("Shift was logged successfully.");
                else Console.WriteLine("Server returned non-success status.");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Connection error: {ex.Message}");
            }

            await EnterToReturn();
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


        private async static Task<T?> SafeCall<T>(Func<Task<T>> func) where T:class
        {
            try
            {
                return await func();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Connection error: {ex.Message}");
                Console.WriteLine($"\nPress ENTER to return.");
                Console.ReadLine();
                return null;
            }
            catch
            {
                Console.WriteLine($"Unexpected error. Press ENTER to return.");
                Console.ReadLine();
                return null;
            }
        }

        private async Task PrintShifts(List<Shift> shiftList)
        {
            Console.Clear();
            foreach (var shift in shiftList)
            {
                var hours = (shift.ShiftDuration / 60).ToString("00");
                var mins = (shift.ShiftDuration % 60).ToString("00");
                Console.WriteLine($"{shift.Id}\t{shift.ShiftStart}\t{shift.ShiftEnd}\t{hours}h {mins}m");
            }
            await EnterToReturn();
        }
    }
}
