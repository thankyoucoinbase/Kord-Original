using System;

namespace Unity.XR.CoreUtils.Datums
{
	[Serializable]
	public class IntDatumProperty : DatumProperty<int, IntDatum>
	{
		public IntDatumProperty(int value)
		{
		}

		public IntDatumProperty(IntDatum datum)
		{
		}
	}
}
