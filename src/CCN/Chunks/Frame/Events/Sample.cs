using CTFAK.Memory;

namespace CTFAK.MMFParser.EXE.Loaders.Events.Parameters
{
	public class Sample : ParameterCommon
	{
		public int Handle;
		public string Name;
		public int Flags;

		public override void Read(ByteReader reader)
		{
			Handle = reader.ReadInt16();
			Flags = reader.ReadUInt16();
		}
	}
}
