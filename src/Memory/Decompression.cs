using System.IO;
using System.IO.Compression;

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
			using var inputStream = new MemoryStream(data);
			using var zlibStream = new ZLibStream(inputStream, CompressionMode.Decompress);
			using var outputStream = new MemoryStream();

			zlibStream.CopyTo(outputStream);
			return outputStream.ToArray();
		}

		public static byte[] DecompressBlock(ByteReader reader, int size)
		{
			return DecompressBlock(reader.ReadBytes(size));
		}
	}
}
