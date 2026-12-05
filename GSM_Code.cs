using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Sports_Equipment_Borrowing_Management_System
{
    public class GSM_Code
    {
        private readonly string _portName;
        private readonly int _baudRate;

        public GSM_Code(string portName = "COM6", int baudRate = 9600)
        {
            _portName = portName;
            _baudRate = baudRate;
        }

        public void SendSms(string phoneNumber, string message)
        {
            string normalizedNumber = NormalizePhoneNumber(phoneNumber);

            MessageBox.Show("Normalized Number: " + normalizedNumber);

            string cleanMessage = message.Replace("\r\n", " ").Replace("\n", " ");

            using (SerialPort gsmPort = new SerialPort(_portName, _baudRate))
            {
                gsmPort.DataBits = 8;
                gsmPort.Parity = Parity.None;
                gsmPort.StopBits = StopBits.One;
                gsmPort.Handshake = Handshake.None;
                gsmPort.Encoding = Encoding.ASCII;
                gsmPort.ReadTimeout = 3000;
                gsmPort.WriteTimeout = 3000;

                gsmPort.DtrEnable = false;
                gsmPort.RtsEnable = false;

                gsmPort.Open();
                Thread.Sleep(500);

                // Cancel any leftover '>' prompt first, then wake up / verify AT link
                gsmPort.Write(new byte[] { 27 }, 0, 1);
                Thread.Sleep(300);
                gsmPort.DiscardInBuffer();

                bool atReady = false;
                for (int i = 0; i < 3; i++)
                {
                    try
                    {
                        gsmPort.DiscardInBuffer();
                        gsmPort.Write("AT\r");
                        ReadResponse(gsmPort, "OK", 2000);
                        atReady = true;
                        break;
                    }
                    catch (TimeoutException)
                    {
                        Thread.Sleep(400);
                    }
                }

                if (!atReady)
                    throw new TimeoutException($"No AT response from SIM800C on {_portName}. Check TX/RX wiring and make sure no other program is using the port.");


                SendCommand(gsmPort, "AT+CMEE=2\r", "OK", 5000);

                string reg = SendCommand(gsmPort, "AT+CREG?\r", "OK", 5000);

                string csq = SendCommand(gsmPort, "AT+CSQ\r", "OK", 5000);

                if (!reg.Contains(",1") && !reg.Contains(",5"))
                    throw new Exception($"SIM800C not registered on 2G network.\n{reg}\n{csq}");

                SendCommand(gsmPort, "AT+CMGF=1\r", "OK", 5000);

                string response = "";
                bool sent = false;

                for (int attempt = 1; attempt <= 3; attempt++)
                {
                    try
                    {
                        gsmPort.DiscardInBuffer();
                        gsmPort.Write("AT+CMGS=\"" + normalizedNumber + "\"\r");
                        string prompt = ReadResponse(gsmPort, ">", 10000);
                        if (!prompt.Contains(">"))
                            throw new Exception("Did not receive '>' prompt from GSM module.");

                        gsmPort.Write(cleanMessage);
                        Thread.Sleep(300);
                        gsmPort.Write(new byte[] { 0x1A }, 0, 1);

                        response = ReadResponse(gsmPort, "+CMGS:", 30000);

                        if (response.Contains("+CMGS:") && response.Contains("OK"))
                        {
                            sent = true;
                            break;
                        }

                        if (response.Contains("+CMGS:"))
                        {
                            sent = true;
                            break;
                        }
                    }
                    catch (Exception ex) when (attempt < 3 &&
                        (ex.Message.Contains("User busy") ||
                         ex.Message.Contains("+CMS ERROR:") ||
                         ex is TimeoutException))
                    {
                        gsmPort.Write(new byte[] { 27 }, 0, 1);
                        Thread.Sleep(4000);
                    }
                }

                if (!sent)
                    throw new Exception($"SMS not confirmed after retries.\n{reg}\n{csq}\n{response}");
            }
        }

        private string SendCommand(SerialPort port, string command, string expected, int timeoutMs)
        {
            port.DiscardInBuffer();
            port.Write(command);
            return ReadResponse(port, expected, timeoutMs);
        }

        private string ReadResponse(SerialPort port, string expected, int timeoutMs)
        {
            StringBuilder response = new StringBuilder();
            Stopwatch stopwatch = Stopwatch.StartNew();

            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                response.Append(port.ReadExisting());
                string result = response.ToString();

                if (result.Contains("+CMS ERROR:") ||
                    result.Contains("+CME ERROR:") ||
                    result.Contains("ERROR"))
                {
                    throw new Exception("GSM Error:\n" + result);
                }

                if (result.Contains(expected))
                    return result;

                Thread.Sleep(100);
            }

            throw new TimeoutException(
      "GSM response timeout.\n" +
      "Waiting for: " + expected + "\n" +
      "Received: " + response
  );
        }

        public static string NormalizePhoneNumber(string number)
        {
            number = number.Trim()
                           .Replace(" ", "")
                           .Replace("-", "")
                           .Replace("(", "")
                           .Replace(")", "")
                           .Replace(".", "");

            if (number.StartsWith("09") && number.Length == 11)
                return "+63" + number.Substring(1);

            if (number.StartsWith("+639") && number.Length == 13)
                return number;

            if (number.StartsWith("639") && number.Length == 12)
                return "+" + number;

            if (number.StartsWith("9") && number.Length == 10)
                return "+63" + number;

            throw new Exception("Invalid Philippine mobile number: " + number);
        }
    }
}