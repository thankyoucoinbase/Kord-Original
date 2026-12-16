namespace Newtonsoft.Json.Linq
{
	public class JsonLoadSettings
	{
		private CommentHandling _commentHandling;

		private LineInfoHandling _lineInfoHandling;

		private DuplicatePropertyNameHandling _duplicatePropertyNameHandling;

		public CommentHandling CommentHandling
		{
			get
			{
				return CommentHandling.Ignore;
			}
			set
			{
			}
		}

		public LineInfoHandling LineInfoHandling
		{
			get
			{
				return LineInfoHandling.Ignore;
			}
			set
			{
			}
		}

		public DuplicatePropertyNameHandling DuplicatePropertyNameHandling
		{
			get
			{
				return DuplicatePropertyNameHandling.Replace;
			}
			set
			{
			}
		}
	}
}
