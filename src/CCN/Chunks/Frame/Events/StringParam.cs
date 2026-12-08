using CTFAK.Memory;

namespace CTFAK.MMFParser.EXE.Loaders.Events.Parameters
{
	public class StringParam : ParameterCommon
	{
		public string Value;

		public override void Read(ByteReader reader)
		{
			Value = reader.ReadYuniversal();
		}
	}
}
