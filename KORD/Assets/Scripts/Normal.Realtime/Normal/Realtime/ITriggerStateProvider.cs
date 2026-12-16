namespace Normal.Realtime
{
	internal interface ITriggerStateProvider
	{
		bool IsSet(int hash);

		void Clear();
	}
}
