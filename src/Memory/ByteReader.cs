using System;
using System.Drawing;
using System.IO;
using System.Text;
using CTFAK.Utils;

namespace CTFAK.Memory
{
	public class ByteReader : BinaryReader
	{
		public ByteReader(Stream input) : base(input) { }
		public ByteReader(Stream input, Encoding encoding) : base(input, encoding) { }
		public ByteReader(byte[] data) : base(new MemoryStream(data)) { }
		public ByteReader(string path, FileMode fileMode) : base(new FileStream(path, fileMode)) { }
		public void Seek(long offset, SeekOrigin seekOrigin = SeekOrigin.Begin) => BaseStream.Seek(offset, seekOrigin);
		public void Skip(long count) => BaseStream.Seek(count, SeekOrigin.Current);
		public long Tell() => BaseStream.Position;
		public long Size() => BaseStream.Length;
		public bool HasMemory(int size) => Size() - Tell() >= size;

		public ushort PeekUInt16()
		{
			ushort value = ReadUInt16();
			Seek(-2, SeekOrigin.Current);
			return value;
		}

		public byte PeekByte()
		{
			byte value = ReadByte();
			Seek(-1, SeekOrigin.Current);
			return value;
		}

		public short PeekInt16()
		{
			short value = ReadInt16();
			Seek(-2, SeekOrigin.Current);
			return value;
		}

		public int PeekInt32()
		{
			int value = ReadInt32();
			Seek(-4, SeekOrigin.Current);
			return value;
		}

		public string ReadAscii(int length = -1)
		{
			string str = string.Empty;
			if (Tell() >= Size()) return str;
			if (length >= 0)
			{
				for (int i = 0; i < length; i++)
				{
					str += Convert.ToChar(ReadByte());
				}
			}
			else
			{
				byte b = ReadByte();
				while (b != 0)
				{
					str += Convert.ToChar(b);
					if (Tell() >= Size()) break;
					b = ReadByte();
				}
			}

			return str;
		}

		public string ReadWideString(int length = -1)
		{
			string str = string.Empty;
			if (Tell() >= Size()) return str;
			if (length >= 0)
				for (int i = 0; i < length; i++)
					str += Convert.ToChar(ReadUInt16());
			else
			{
				var b = ReadUInt16();
				while (b != 0)
				{
					str += Convert.ToChar(b);
					if (Tell() >= Size()) break;
					b = ReadUInt16();
				}
			}

			return str;
		}

		public string ReadYuniversal(int len = -1)
		{
			if (Settings.Unicode)
				return ReadWideString(len);
			else
				return ReadAscii(len);
		}

		public Color ReadColor()
		{
			var r = ReadByte();
			var g = ReadByte();
			var b = ReadByte();
			var a = ReadByte();

			return Color.FromArgb(a, r, g, b);
		}

		public Color ReadABGR()
		{
			var b = ReadByte();
			var g = ReadByte();
			var r = ReadByte();
			var a = ReadByte();

			return Color.FromArgb(a, r, g, b);
		}

		public override byte[] ReadBytes(int count = -1)
		{
			if (count == -1) return base.ReadBytes((int)this.Size());
			return base.ReadBytes(count);
		}
	}
}
