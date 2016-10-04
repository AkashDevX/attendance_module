using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Data;
using System.Windows.Forms;
namespace cc_attendance.att_utility
{
    public class CSVManager
    {
        private string fileName;
        private static string delimiter = ",";
        public CSVManager()
        {
        }          

        /// <summary>
        /// Get data from the selected Comma-Separated Values(CSV) file
        /// </summary>
        /// <param name="fileName">Path of the Comma-Separated Values(CSV) File</param>
        /// <returns>Dataset</returns>
        public static DataSet GetDataFromCSV(string fileName)
        {
            
            DataSet dataset = new DataSet();
            StreamReader csvReader = null;

            //checking whether csv file exists
            if (File.Exists(fileName))
            {
                //create the object of StreamReader
                 csvReader = new StreamReader(fileName);
            }
            else
            {
                MessageBox.Show("Given CSV file does not exist please check whether the given file path is correct", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return dataset;
            }
            try
            {

                DataRow drr = null;

                //Reading data from csv and assign it to alldata variable
                string allData = csvReader.ReadToEnd();

                string[] rows = null;

                if (allData.Length > 0)
                {
                    rows = allData.Split("\n".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

                    //check whether csv column and datatable columns are equal
                    string[] columns = rows[0].Split(delimiter.ToCharArray(),StringSplitOptions.RemoveEmptyEntries);

                    DataTable csvTable = CreateDynamicTable(columns, rows);
                    dataset.Tables.Add(csvTable);

                }
                else
                {
                    MessageBox.Show("No data found in CSV file, please check the content of the file","Empty CSV File",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                }
                csvReader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                csvReader.Close();
                
            }
            return dataset;
        }

        private static bool CompareColumnNames(string[] csvColumns, DataTable tempTable)
        {
            bool valid = true;
            for (int i = 0; i < csvColumns.Length; i++)
            {
                Application.DoEvents();
                if (!tempTable.Columns.Contains(csvColumns[i].Trim()))
                {
                    valid = false;
                    return valid;
                }
            }
            return valid;
        }

        private static string[] CreateDataRow(string[] rowItems,DataTable tempTable, int rowNo)
        {
            for (int i = 0; i < rowItems.Length; i++)
            {
                if (rowItems[i].Trim().Length > 0)
                {
                    rowItems[i] = rowItems[i].Trim();
                    
                }
                else
                {
                    MessageBox.Show("Null value found in Row: " + rowNo.ToString() + " Column: " + tempTable.Columns[i].Caption, "Empty Value Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return null; ;
                }
            }
            return rowItems;
        }

        private static DataTable CreateDynamicTable(string[] columns, string[] rows)
        {
            DataTable tempTB = new DataTable("tempTB");
            tempTB.Columns.Clear();
            for (int i = 0; i < columns.Length; i++)
            {
                tempTB.Columns.Add(columns[i].Trim());
            }

            for (int i = 1; i < rows.Length; i++)
            {
                Application.DoEvents();

                
                string[] rowItems = rows[i].Split(delimiter.ToCharArray());

                if (tempTB.Columns.Count != rowItems.Length)
                {
                    MessageBox.Show("Empty values found in csv file, please make you have inserted all the data correctly \n"
                        + "Row no: " + i.ToString(), "Empty Value Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return null;
                }
                else
                {
                    tempTB.Rows.Add(CreateDataRow(rowItems, tempTB, i));
                }  
                
            }
            return tempTB;
        }
    }
}
