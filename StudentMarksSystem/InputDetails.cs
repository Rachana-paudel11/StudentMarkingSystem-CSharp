using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;
using System.CodeDom.Compiler;
using System.Text.RegularExpressions;
using System.ComponentModel;

namespace StudentMarksSystem
{
    class InputDetails
    {
        public string sConcateFilePath;
        public string sStudentName;
        public string sStudentNumber;
        public int[] iArrMarks;
        public int iTotal;
        public double dAverage;
        public string sStatus;
        public string sFilePath = "D://ISMT programming//C#//StudentMarksSystem//";
       
        public int iMenu(int iSelect)
        {
            //Prompts menu to the user to make selection
            Console.WriteLine($"\nMenu -- choose any option (1 to 5)\n\n1.Create new student record." +
                              $"\n2.Enter marks." +
                              $"\n3.Updates student's marks." +
                              $"\n4.Show student's record." +
                              $"\n5.Exit the program.\n");
            Console.Write($"The user entered option: ");
            iSelect = Convert.ToInt32(Console.ReadLine());//string is converted to integer
            return iSelect;
        }
        public void GenerateRandomStudentNumber()
        {
            string sRandomNumber;
            string sConfirmRecord;

            do
            {

                do
                {
                    Console.WriteLine("\nStudent Name, only contains letter");
                    Console.Write($"Enter Student Name: ");
                    sStudentName = Console.ReadLine();

                }
                //The name must contain only letters(A–Z or a–z), with no digits, spaces, or special characters
                while (Regex.IsMatch(sStudentName, @"^[A-Za-z]+$") != true); //Continues until the condition get satidfied
                


                Console.WriteLine("\nGenerating a random number..");
                //Using try catch 
                try
                {
                    //Generating 8-digit random number
                    Random obj = new Random();
                    sRandomNumber = obj.Next(10000000, 99999999).ToString();
                    sStudentNumber = sRandomNumber; //Storing random number 
                    
                    Console.Write($"Unique student number: {sStudentNumber}");
                }
                catch (Exception e) //Throws an exception if unique code is not generated..
                {
                    Console.WriteLine($"Couldn't generate 8 - digit number.\n{e}");
                }

              
                Console.WriteLine($"\n\nConfirm the new student record:" +
                    $"\n1.New student Name: {sStudentName}" +
                    $"\n2.Student Number: {sStudentNumber}" +
                    $"\n\nConfirm this new record(Y/N)");
                sConfirmRecord = Console.ReadLine().ToUpper();

            } while (sConfirmRecord != "Y"); //Continues until student name and student number are validated
            
            
            Console.Clear(); //Clearing above contents
            PressRandom(); //Calling a function to continue program after clearing everything above content

            //Adding new record of student data to .Txt file by creating object of SaveStudentDetails class
            SaveStudentDetails NewRecord = new SaveStudentDetails();
            NewRecord.sStudentName = this.sStudentName;
            NewRecord.sStudentNumber = this.sStudentNumber; //".this" refers to current InputDetails object

            //Calls a method to add new record of the student
            NewRecord.AddNewRecord();

            

        }
        public void Marks()
        {
            string sChoice = " ";
            
            int iNoOfModule = 6;

            iArrMarks = new int[iNoOfModule];

            do
            {
                //Prompts to take user input of student number
                Console.Write("Enter student number to add details: ");
                sStudentNumber = Console.ReadLine();

                //Combine base file with student's number 
                string sConcateFilePath = sFilePath + sStudentNumber.Trim() + ".txt";

                bool IfExists = File.Exists(sConcateFilePath); //To check if file exists or not
                if (IfExists == false)
                {
                    Console.WriteLine($"\n{sConcateFilePath}.txt doesn't exist.");
                    return;

                }
                else
                {
                    Console.WriteLine("Data Retrieved Successfully");
                    

                    for (int i = 0; i <= 5; i++)
                    {
                        while (true)
                        {
                            Console.Write($"\nMarks for {i + 1}.Module: ");
                            int temp = Convert.ToInt32(Console.ReadLine());
                            if (temp > 0 && temp < 100) //Marks must be between 0 to 100
                            {
                                iArrMarks[i] = temp;
                                iTotal += iArrMarks[i];
                                break;
                            }
                            else
                            {
                                Console.WriteLine("\nKindly, enter marks within range of 1 to 100");
                            }
                        }

                    }
                }
                Console.Write($"\nTotal Marks: {iTotal}");

                //Finding Average
                dAverage = (double)iTotal / iNoOfModule;
                Console.WriteLine($"Average Marks: {dAverage}");

                //Check if fail or pass
                if (dAverage >= 40)
                {
                    sStatus = "Pass";
                    Console.WriteLine($"Status: {sStatus}");
                }
                else
                {
                    sStatus = "Fail";
                    Console.WriteLine($"Status: {sStatus}");
                }

                //Create a new object of the SaveStudentDetails class
                SaveStudentDetails MarksObj = new SaveStudentDetails();
                MarksObj.sStudentNumber = this.sStudentNumber; 
                MarksObj.iArrMarks = this.iArrMarks;
                MarksObj.iTotal = this.iTotal;
                MarksObj.dAverage = this.dAverage;
                MarksObj.sStatus = this.sStatus;

                //Calls a method to save the marks
                MarksObj.MarksAdded();


                Console.WriteLine($"\nDo you want to add another students' record?(y/n)");
                sChoice = Console.ReadLine().ToLower();


            } while (sChoice == "y");

            Console.Clear(); //Clearing above contents
            PressRandom(); //Calling a function to continue program after clearing everything above content
        }

        //To update students marks
        public void UpdatedMarks()
        {
            string sChoice = " ";

            int iNoOfModule = 6;

            iArrMarks = new int[iNoOfModule];

            do
            {
                Console.Write("Enter student number to view details: "); //Entering number to check 
                sStudentNumber = Console.ReadLine();


                string sConcateFilePath = sFilePath + sStudentNumber.Trim() + ".txt"; //Concating actual file path and student number to check .txt file or not

                bool IfExists = File.Exists(sConcateFilePath);
                if (IfExists == false) //If not exists
                {
                    Console.WriteLine($"\nFile couldn't find: {sConcateFilePath}");
                    return;
                }
                else //If exits
                {
                    Console.WriteLine("Record found.\n");
                    for (int i = 0; i <= 5; i++)
                    {
                        while (true)
                        {
                            Console.Write($"Updated Marks for {i + 1}.Module: ");
                            int temp = Convert.ToInt32(Console.ReadLine());
                            if (temp > 0 && temp < 100)
                            {
                                iArrMarks[i] = temp;
                                iTotal += iArrMarks[i];
                                break;
                            }
                            else
                            {
                                Console.WriteLine("\nKindly, enter marks within range of 1 to 100");
                            }
                        }

                    }
                    Console.WriteLine($"\nTotal Marks: {iTotal}");

                    //Finding Average
                    dAverage = (double)iTotal / iNoOfModule;
                    Console.WriteLine($"Average Marks: {dAverage}");

                    //Check if fail or pass
                    if (dAverage >= 40)
                    {
                        sStatus = "Pass";
                        Console.WriteLine($"Status: {sStatus}");
                    }
                    else
                    {
                        sStatus = "Fail";
                        Console.WriteLine($"Status: {sStatus}");
                    }
                    
                }
                //Create a new object of the SaveStudentDetails class
                    SaveStudentDetails UpdatedMarksObj = new SaveStudentDetails();
                    UpdatedMarksObj.sStudentNumber = this.sStudentNumber;
                    UpdatedMarksObj.iArrMarks = this.iArrMarks;
                    UpdatedMarksObj.iTotal = this.iTotal;
                    UpdatedMarksObj.dAverage = this.dAverage;
                    UpdatedMarksObj.sStatus = this.sStatus;

                    //Calls a method to save updated marks
                    UpdatedMarksObj.UpdatedMarksAdded();

                    Console.WriteLine($"\nDo you want to update another students' record?(y/n)");
                    sChoice = Console.ReadLine().ToLower();
                
            } while (sChoice == "y");

            Console.Clear(); //Clearing above contents
            PressRandom(); //Calling a function to continue program after clearing everything above content
        }
        
        public  void ViewARecord()
        {
           
            Console.Write("Enter student number to view details: ");
            sStudentNumber = Console.ReadLine();

            Console.Clear(); //Clears above content
            PressRandom(); //Calling a function to continue program after clearing everything above content

            //If entered number matches it'll show overall action taken to student's record
            try
            {
                SaveStudentDetails show = new SaveStudentDetails();
                show.sStudentNumber = this.sStudentNumber;
                show.ShowRecord();
            }
            catch(Exception ex) //If doesn't matche, will throw an exception
            {
                Console.WriteLine($"File doesn't exist.");
            }

        }
        // This method pauses the program and waits for the user to press any key
        public void PressRandom()
        {
            // Display a message asking the user to press any key
            Console.WriteLine("\nPress any key to continue...");

            // Waits for the user to press a key (does not display the key pressed)
            Console.ReadKey();
        }

    }
}
