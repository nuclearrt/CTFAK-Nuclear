using System.Collections.Generic;
using System.Threading.Tasks;
using CTFAK.CCN.Chunks;
using CTFAK.Memory;
using CTFAK.Utils;

namespace CTFAK.Core.CCN.Chunks.Banks.ImageBank
{
	public class ImageBank : ChunkLoader
	{
		public static List<Task> imageReadingTasks = [];

		public Dictionary<int, FusionImage> Items = [];

		public string bankHash = "";

		public static FusionImage CreateImage()
		{
			if (Settings.TwoFivePlus)
				return new TwoFivePlusImage();
			return new NormalImage();
		}
		public override void Read(ByteReader reader)
		{
			var count = reader.ReadInt32();
			for (var i = 0; i < count; i++)
			{
				var newImg = CreateImage();
				newImg.Read(reader);
				Items.Add(newImg.Handle, newImg);
				bankHash += newImg.Checksum;

				if (reader.Tell() >= reader.Size())
					break;
			}

			foreach (var task in imageReadingTasks) task.Wait();
			imageReadingTasks.Clear();
		}
	}
}
