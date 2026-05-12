using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
                                                                                                                                                                                                                                                                     
namespace StudentMarksSystem
{
    class MainMenu: InputDetails //Inheritance
    {
        public void Menu()
        {
            //Initializing the variables 
            int iSelect = 0; //Fr
            int iSelectedOpt = 0;

            do
            {

                //Calling menu function to showcase menu

                iSelectedOpt = iMenu(iSelect); //Passing argument

                Console.WriteLine($"\nSelected option: {iSelectedOpt}"); //Choosen option 

                switch (iSelectedOpt) //Runs the case which matches the selected option
                {
                    case 1:
                        {
                            GenerateRandomStudentNumber();

                        }
                        break;
                    case 2:
                        {
                            Marks();
                        }
                        break;
                    case 3:
                        {
                            UpdatedMarks();
                        }
                        break;
                    case 4:
                        {
                            ViewARecord();
                        }
                        break;
                    case 5:
                        {
                            Console.WriteLine("Program disclose");
                        }
                        break;
                    default:
                        {
                            Console.WriteLine($"\n{iSelect} Not provided in menu."); //
                        }
                        break;
                }
            } while (iSelectedOpt != 5); //This block of code keep on running until the user select "5"



        }
    }
}
