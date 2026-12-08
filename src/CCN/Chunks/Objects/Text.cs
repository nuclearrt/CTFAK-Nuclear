using System.Collections.Generic;
using System.Drawing;
using CTFAK.Memory;

namespace CTFAK.CCN.Chunks.Objects
{
	public class Text : ChunkLoader
	{
		public int Width;
		public int Height;
		public List<Paragraph> Items = [];

		public override void Read(ByteReader reader)
		{
			var currentPos = reader.Tell();
			var size = reader.ReadInt32();
			Width = reader.ReadInt32();
			Height = reader.ReadInt32();
			List<int> itemOffsets = [];
			var offCount = reader.ReadInt32();
			for (int i = 0; i < offCount; i++)
			{
				itemOffsets.Add(reader.ReadInt32());
			}
			foreach (int itemOffset in itemOffsets)
			{
				reader.Seek(currentPos + itemOffset);
				var par = new Paragraph();
				par.Read(reader);
				Items.Add(par);
			}
		}
	}

	public class Paragraph : ChunkLoader
	{
		public ushort FontHandle;
		public BitDict Flags = new(
		[
			"HorizontalCenter",
			"RightAligned",
			"VerticalCenter",
			"BottomAligned",
			"None", "None", "None", "None",
			"Correct",
			"Relief"
		]);

		public string Value;
		public Color Color;

		public override void Read(ByteReader reader)
		{
			FontHandle = reader.ReadUInt16();
			Flags.flag = reader.ReadUInt16();
			Color = reader.ReadColor();
			Value = reader.ReadYuniversal();
		}
	}
}
