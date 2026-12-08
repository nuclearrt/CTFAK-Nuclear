using CTFAK.Memory;

namespace CTFAK.MMFParser.EXE.Loaders.Events.Parameters
{
	public class Every : ParameterCommon
	{
		public int Delay;
		public int Compteur;

		public override void Read(ByteReader reader)
		{
			Delay = reader.ReadInt32();
			Compteur = reader.ReadInt32();
		}
	}
}
