using CTFAK.Memory;

namespace CTFAK.MMFParser.EXE.Loaders.Events.Parameters
{
	public class Zone : ParameterCommon
	{
		public short X1;
		public short Y1;
		public short X2;
		public short Y2;

		public override void Read(ByteReader reader)
		{
			X1 = reader.ReadInt16();
			Y1 = reader.ReadInt16();
			X2 = reader.ReadInt16();
			Y2 = reader.ReadInt16();
		}
	}
}
