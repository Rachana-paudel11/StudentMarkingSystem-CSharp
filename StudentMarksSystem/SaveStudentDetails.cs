using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace StudentMarksSystem
{
    class SaveStudentDetails: InputDetails //Inheritance
    {

        //Creating a function to write and read new student record as a txt file i.e, student name and student number
        public void AddNewRecord()
        {
            //Combine base file path with the student number and creates file with student number
            string sConcateFilePath = sFilePath + sStudentNumber.Trim() + ".txt";

            // Open the file in append mode to add new content without overwriting
            using (StreamWriter NewRecord = new StreamWriter(sConcateFilePath, append: true))
            {
                // Write the student details to the file
                NewRecord.WriteLine($"\nInsert New Student record: ");
                NewRecord.WriteLine($"Student Number: {sStudentName}");
                NewRecord.WriteLine($"Student Number: {sStudentNumber}");

            }
            Console.WriteLine("New student record added.."); //Displays in console

            string ViewNewRecord;
            // Open the file in read mode 
            using (StreamReader view = new StreamReader(sConcateFilePath))
            {

                ViewNewRecord = view.ReadToEnd();
            }
            //Display the content that was just added to the file
            Console.WriteLine($"Showing data added using console..\n{ViewNewRecord}");


        }
        
        //Creating a function to add marks of new student's mark to their individual record file
        public void MarksAdded()
        {
            //Combine base file path with the student number and creates file with student number
            string sConcateFilePath = sFilePath + sStudentNumber.Trim() + ".txt";
            try
            {
                using (StreamWriter writer = new StreamWriter(sConcateFilePath, append: true))
                {

                    writer.WriteLine("\nAdding marks: "); //Heading
                    // Write marks for each module
                    for (int i = 0; i <= 5; i++)
                    {
                        writer.WriteLine($"Marks for {i + 1}.Module: {iArrMarks[i]}");
                    }
                    // Write total, average, and pass/fail status
                    writer.WriteLine();
                    writer.WriteLine($"Total Marks: {iTotal}");
                    writer.WriteLine($"Average Marks: {dAverage}");
                    writer.WriteLine($"Status Marks: {sStatus}");
                }
            }
            catch (Exception ex)
            {
                //Handle any exceptions
                Console.WriteLine($"Exception occurs.");
                Console.WriteLine(ex); //Print detailed error
            }
            
        }

        //Creating a function to write updated marks to the existing studend record file
        public void UpdatedMarksAdded()
        {
            //Combine base file path and student number to get full path
            string sConcateFilePath = sFilePath + sStudentNumber.Trim() + ".txt";
            try
            {
                // Open the file in append mode to keep old data and just add updates at the end
                using (StreamWriter writer = new StreamWriter(sConcateFilePath, append: true))
                {
                    writer.WriteLine("\nUpdated marks: ");//Heading
                    
                    // Write updated marks 
                    for (int i = 0; i <= 5; i++)
                    {
                        writer.WriteLine($"Updated Marks for {i + 1}.Module: {iArrMarks[i]}");
                    }
                    // Write updated total, average, and status
                    writer.WriteLine();
                    writer.WriteLine($"Updated Total Marks: {iTotal}");
                    writer.WriteLine($"Updated Average Marks: {dAverage}");
                    writer.WriteLine($"Updated Status Marks: {sStatus}");
                }
            }
            catch (Exception ex)
            {
                //Handle exceptions
                Console.WriteLine($"Exception occurs.");
                Console.WriteLine(ex);
            }

        }

        //The method to show entire contentof a student's record file i.e, adding a new record, adding a marks, updating a maks mark
        public void ShowRecord()
        {
            //Combine base file with student's number 
            string sConcateFilePath = sFilePath + sStudentNumber.Trim() + ".txt";
            string ViewRec;

            //Opening file for reading
            using (StreamReader show = new StreamReader(sConcateFilePath))
            {

                ViewRec = show.ReadToEnd();
            }

            // Display the content in the console
            Console.WriteLine($"Showing data added using console..\n{ViewRec}");
            
        }
        
    }
}
