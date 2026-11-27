namespace NvTriStripDotNet
{
    internal class FaceInfo : IEquatable<FaceInfo>
    {
        /// <summary>
        /// Vertex index 0.
        /// </summary>
        public int  V0;

        /// <summary>
        /// Vertex index 1.
        /// </summary>
        public int  V1;

        /// <summary>
        /// Vertex index 2.
        /// </summary>
        public int  V2;

        /// <summary>
        /// Real strip Id.
        /// </summary>
        public int  StripId;

        /// <summary>
        /// Strip Id in an experiment.
        /// </summary>
        public int  TestStripId;

        /// <summary>
        /// In what experiment was it given an experiment Id?
        /// </summary>
        public int ExperimentId;

        /// <summary>
        /// If true, will be deleted when the strip it's in is deleted.
        /// </summary>
        public bool IsFake;

        public FaceInfo( int v0, int v1, int v2, bool isFake = false )
        {
            V0           = v0;
            V1           = v1;
            V2           = v2;
            StripId      = -1;
            TestStripId  = -1;
            ExperimentId = -1;
            IsFake      = isFake;
        }

        public override bool Equals( object? obj )
        {
            return Equals( obj as FaceInfo );
        }

        public bool Equals( FaceInfo? other )
        {
			if (other is null)
			{
				return false;
			}
            return  V0 == other.V0 &&
					V1 == other.V1 &&
                    V2 == other.V2 &&
                    StripId == other.StripId &&
                    TestStripId == other.TestStripId &&
                    ExperimentId == other.ExperimentId &&
                    IsFake == other.IsFake;
        }

        public override int GetHashCode()
		{
			return HashCode.Combine(V0, V1, V2, StripId, TestStripId, ExperimentId, IsFake);
		}

        public static bool operator ==( FaceInfo info1, FaceInfo info2 )
        {
            return EqualityComparer<FaceInfo>.Default.Equals( info1, info2 );
        }

        public static bool operator !=( FaceInfo info1, FaceInfo info2 )
        {
            return !( info1 == info2 );
        }
    }
}