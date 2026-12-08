using CTFAK.Memory;

namespace CTFAK.MMFParser.EXE.Loaders.Events.Parameters
{
	public class Short : ParameterCommon
	{
		public short Value;

		public override void Read(ByteReader reader)
		{
			Value = reader.ReadInt16();
		}
	}
}
