using System;
using System.Collections.Generic;
using System.Text;

namespace LabContracts
{
    /// <summary>
    /// Writes ShelfCount records to a text file and signs IDisposable so a using block
    /// always writes the footer and closes the file, even when the code inside throws.
    /// </summary>
    public class CountLog : IDisposable
    {
        private StreamWriter writer;
        private string path;
        private int count;
        private bool isClosed;

        /// <summary>The file this log writes to.</summary>
        public string Path { get { return path; } }

        /// <summary>How many records have been written so far.</summary>
        public int Count { get { return count; } }

        /// <summary>True once Dispose has closed the file.</summary>
        public bool IsClosed { get { return isClosed; } }

        /// <summary>Opens the file, writes the LOG OPENED line, and starts the count at zero.</summary>
        public CountLog(string path)
        {
            this.path = path;
            writer = new StreamWriter(path);
            writer.WriteLine("LOG OPENED");
            count = 0;
            isClosed = false;
        }

        /// <summary>Adds one to the count and writes one numbered line for the record.</summary>
        public void Write(ShelfCount r)
        {
            count++;
            writer.WriteLine(string.Format("{0,3} {1}", Count, r));
        }

        /// <summary>
        /// Writes the footer and closes the file. Does nothing if already closed, and never throws,
        /// so it is safe to call from a using block and again from the caller's own code.
        /// </summary>
        public void Dispose()
        {
            if (isClosed)
            {
                return;
            }

            try
            {
                writer.WriteLine(String.Format("LOG CLOSED, {0} lines written", Count));
                writer.Close();
            }
            catch (Exception)
            {
                // Dispose must never throw, so a failure here is swallowed.
            }
            finally
            {
                isClosed = true;
            }
        }
    }
}