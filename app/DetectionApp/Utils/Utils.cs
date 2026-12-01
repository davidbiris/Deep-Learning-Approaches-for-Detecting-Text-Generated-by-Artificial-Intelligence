using DocumentFormat.OpenXml.Packaging;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Reflection.PortableExecutable;

namespace DetectionApp.Utils
{
	public static class Utils
	{
		public static bool CheckRegisterInputs(string email, string password, string firstname, string lastname, string role)
		{
			if (email.Length == 0 ||
				password.Length == 0 ||
				firstname.Length == 0 ||
				lastname.Length == 0 ||
				role.Length == 0)
			{
				return false;
			}

			string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
			Regex regex = new Regex(pattern);

			if (!regex.IsMatch(email))
			{
				return false;
			}

			return true;
		}

		public static bool CheckLoginInputs(string email, string password)
		{
			if (email.Length == 0 ||
				password.Length == 0)
			{
				return false;
			}

			return true;
		}

		public static bool IsPdf(string filePath)
		{
			string extension = Path.GetExtension(filePath);
			return extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase);
		}

		public static bool IsPdf(Stream stream)
		{
			byte[] buffer = new byte[4];
			stream.Read(buffer, 0, buffer.Length);
			string header = Encoding.ASCII.GetString(buffer);
			return header.Equals("%PDF", StringComparison.OrdinalIgnoreCase);
		}

		public static bool IsWord(string filePath)
		{
			string extension = Path.GetExtension(filePath);
			return extension.Equals(".docx", StringComparison.OrdinalIgnoreCase);
		}
		public static bool IsWord(Stream stream)
		{
			// DOCX files start with PK (ZIP archive)
			byte[] buffer = new byte[2];
			stream.Read(buffer, 0, buffer.Length);
			string header = Encoding.ASCII.GetString(buffer);
			return header.Equals("PK", StringComparison.OrdinalIgnoreCase);
		}

		public static bool IsTxt(string filePath)
		{
			string extension = Path.GetExtension(filePath);
			return extension.Equals(".txt", StringComparison.OrdinalIgnoreCase);
		}


		public static bool IsTxt(Stream stream)
		{
			return true; 
		}


		public static string ExtractTextFromPdf(string filePath)
		{
			using (PdfReader pdfReader = new PdfReader(filePath))
			{
				return TextFromPdf(pdfReader);
			}
		}

		public static string ExtractTextFromPdf(Stream pdfStream)
		{
			using (PdfReader pdfReader = new PdfReader(pdfStream))
			{
				return TextFromPdf(pdfReader);
			}
		}

		private static string TextFromPdf(PdfReader pdfReader)
		{
			using (PdfDocument pdfDoc = new PdfDocument(pdfReader))
			{
				StringWriter textWriter = new StringWriter();
				for (int pageNum = 1; pageNum <= pdfDoc.GetNumberOfPages(); pageNum++)
				{
					PdfPage page = pdfDoc.GetPage(pageNum);
					ITextExtractionStrategy strategy = new SimpleTextExtractionStrategy();
					string text = PdfTextExtractor.GetTextFromPage(page, strategy);
					textWriter.WriteLine(text);
				}

				return textWriter.ToString();
			}
		}



		public static string ExtractTextFromWord(string filePath)
		{
			using (WordprocessingDocument doc = WordprocessingDocument.Open(filePath, false))
			{
				return TextFromWord(doc);	
			}
		}

		public static string ExtractTextFromWord(Stream wordStream)
		{
			using (WordprocessingDocument doc = WordprocessingDocument.Open(wordStream, false))
			{
				return TextFromWord(doc);
			}
		}
		
		private static string TextFromWord(WordprocessingDocument doc)
		{
			if (doc.MainDocumentPart == null)
			{
				return "";
			}

			DocumentFormat.OpenXml.Wordprocessing.Body? body = doc.MainDocumentPart.Document.Body;

			if (body == null)
			{
				return "";
			}

			return body.InnerText;
		}

		public static string ExtractTextFromTxt(string filePath)
		{
			return File.ReadAllText(filePath);
		}

	
		public static string ExtractTextFromTxt(Stream txtStream)
		{
			using (StreamReader reader = new StreamReader(txtStream))
			{
				return reader.ReadToEnd();
			}
		}



		public static int ExtractStudentIdFromString(string selectedItem)
		{
			string[] parts = selectedItem.Split(new string[] { "ID: " }, StringSplitOptions.None);

			var idPart = parts.LastOrDefault();

			if (idPart == null)
			{
				return -1;
			}

			if (int.TryParse(idPart, out int studentId))
			{
				return studentId;
			}
			else
			{
				return -1;
			}
		}
	}
}
