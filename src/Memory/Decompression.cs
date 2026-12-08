using System;
using System.IO;
using Ionic.Zlib;

namespace CTFAK.Memory
{
	public static class Decompressor
	{
		public static byte[] Decompress(ByteReader exeReader, out int decompressed)
		{
			var decompSize = exeReader.ReadInt32();
			var compSize = exeReader.ReadInt32();
			decompressed = decompSize;
			return DecompressBlock(exeReader, compSize);
		}

		public static ByteReader DecompressAsReader(ByteReader exeReader, out int decompressed)
		{
			return new ByteReader(Decompress(exeReader, out decompressed));
		}

		public static byte[] DecompressBlock(byte[] data)
		{
			return ZlibStream.UncompressBuffer(data);
		}

		public static byte[] DecompressBlock(ByteReader reader, int size)
		{
			return ZlibStream.UncompressBuffer(reader.ReadBytes(size));
		}
	}
}
