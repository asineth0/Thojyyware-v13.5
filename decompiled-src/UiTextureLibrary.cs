using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class UiTextureLibrary
{
	private delegate float T0017(float P_0, float P_1);

	[Serializable]
	[CompilerGenerated]
	private sealed class SdfIconClosure
	{
		public static readonly SdfIconClosure _003C_003E9 = new SdfIconClosure();

		public static T0017 _003C_003E9__19_0;

		public static T0017 _003C_003E9__19_1;

		public static T0017 _003C_003E9__19_2;

		public static T0017 _003C_003E9__19_3;

		public static T0017 _003C_003E9__19_4;

		public static T0017 _003C_003E9__19_5;

		public static T0017 _003C_003E9__19_6;

		public static T0017 _003C_003E9__19_7;

		public static T0017 _003C_003E9__19_8;

		public static T0017 _003C_003E9__19_9;

		public static T0017 _003C_003E9__19_10;

		public static T0017 _003C_003E9__19_11;

		public static T0017 _003C_003E9__19_12;

		public static T0017 _003C_003E9__19_13;

		public static T0017 _003C_003E9__19_14;

		public static T0017 _003C_003E9__19_15;

		public static T0017 _003C_003E9__19_16;

		internal float M0058(float P_0, float P_1)
		{
			float num = Mathf.Abs(P_0);
			float num2 = Mathf.Abs(P_1);
			float num3 = (num + num2) * 0.7071f - 6.8f;
			float num4 = (num + num2) * 0.7071f - 3.4f;
			float num5 = Mathf.Max(num3, 0f - num4);
			float num6 = Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 1.7f;
			return Mathf.Min(num5, num6);
		}

		internal float M0059(float P_0, float P_1)
		{
			float num = 13.5f;
			float num2 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + (P_1 + 8.2f) * (P_1 + 8.2f)) - num) - 0.85f;
			float num3 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + (P_1 - 8.2f) * (P_1 - 8.2f)) - num) - 0.85f;
			float num4 = Mathf.Max(Mathf.Abs(P_0) - 9.2f, Mathf.Abs(P_1) - 5.6f);
			float num5 = Mathf.Max(Mathf.Min(num2, num3), num4);
			float num6 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 2.5f) - 0.85f;
			float num7 = Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 0.9f;
			return Mathf.Min(num5, Mathf.Min(num6, num7));
		}

		internal float M0060(float P_0, float P_1)
		{
			float num = Mathf.Abs(P_0);
			float num2 = DistanceToSegment(num, P_1, 0f, 7.6f, 8.2f, 3.2f) - 0.8f;
			float num3 = DistanceToSegment(num, P_1, 8.2f, 3.2f, 0f, -1.2f) - 0.8f;
			float num4 = DistanceToSegment(num, P_1, 8.2f, -1f, 0f, -5.2f) - 0.8f;
			float num5 = DistanceToSegment(num, P_1, 8.2f, -4.6f, 0f, -8.8f) - 0.8f;
			return Mathf.Min(Mathf.Min(num2, num3), Mathf.Min(num4, num5));
		}

		internal float M0061(float P_0, float P_1)
		{
			float num = Mathf.Abs(RoundedBoxDistance(P_0, P_1, 8.2f, 6.8f, 1.4f)) - 0.8f;
			float num2 = DistanceToSegment(P_0, P_1, -2.7f, -6.5f, -2.7f, 6.5f) - 0.7f;
			float num3 = DistanceToSegment(P_0, P_1, 2.7f, -6.5f, 2.7f, 6.5f) - 0.7f;
			return Mathf.Min(num, Mathf.Min(num2, num3));
		}

		internal float M0062(float P_0, float P_1)
		{
			float num = Mathf.Abs(RoundedBoxDistance(P_0, P_1 + 1f, 8.2f, 5.6f, 2f)) - 0.85f;
			float num2 = DistanceToSegment(P_0, P_1, -3.2f, 4.8f, 3.2f, 4.8f) - 1.2f;
			float num3 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + (P_1 + 1f) * (P_1 + 1f)) - 2.8f) - 0.85f;
			return Mathf.Min(Mathf.Min(num, num2), num3);
		}

		internal float M0063(float P_0, float P_1)
		{
			float num = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 6.8f) - 0.85f;
			float num2 = DistanceToSegment(P_0, P_1, -9.5f, 0f, -4.2f, 0f) - 0.85f;
			float num3 = DistanceToSegment(P_0, P_1, 4.2f, 0f, 9.5f, 0f) - 0.85f;
			float num4 = DistanceToSegment(P_0, P_1, 0f, -9.5f, 0f, -4.2f) - 0.85f;
			float num5 = DistanceToSegment(P_0, P_1, 0f, 4.2f, 0f, 9.5f) - 0.85f;
			float num6 = Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 1.1f;
			return Mathf.Min(num, Mathf.Min(num6, Mathf.Min(Mathf.Min(num2, num3), Mathf.Min(num4, num5))));
		}

		internal float M0064(float P_0, float P_1)
		{
			float num = Mathf.Abs(P_0);
			float num2 = DistanceToSegment(num, P_1, 0f, 8.2f, 7.2f, 5.8f) - 0.85f;
			float num3 = DistanceToSegment(num, P_1, 7.2f, 5.8f, 6.4f, -0.5f) - 0.85f;
			float num4 = DistanceToSegment(num, P_1, 6.4f, -0.5f, 0f, -8.5f) - 0.85f;
			float num5 = DistanceToSegment(P_0, P_1, 0f, -4.2f, 0f, 4.2f) - 0.75f;
			return Mathf.Min(Mathf.Min(num2, num3), Mathf.Min(num4, num5));
		}

		internal float M0065(float P_0, float P_1)
		{
			float num = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 8f) - 0.8f;
			float num2 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 4.2f) - 0.75f;
			float num3 = DistanceToSegment(P_0, P_1, 0f, 0f, 5.6f, 5.6f) - 0.85f;
			float num4 = Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 1.3f;
			return Mathf.Min(Mathf.Min(num, num2), Mathf.Min(num3, num4));
		}

		internal float M0066(float P_0, float P_1)
		{
			float num = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 3.8f) - 0.85f;
			float num2 = 100f;
			for (int i = 0; i < 8; i++)
			{
				float num3 = (float)i * (float)Math.PI * 0.25f;
				float num4 = Mathf.Cos(num3);
				float num5 = Mathf.Sin(num3);
				num2 = Mathf.Min(num2, DistanceToSegment(P_0, P_1, num4 * 6.2f, num5 * 6.2f, num4 * 8.8f, num5 * 8.8f) - 0.8f);
			}
			return Mathf.Min(num, num2);
		}

		internal float M0067(float P_0, float P_1)
		{
			float num = DistanceToSegment(P_0, P_1, 7.5f, 7.5f, -8f, 1.2f) - 0.85f;
			float num2 = DistanceToSegment(P_0, P_1, -8f, 1.2f, -1.2f, -1.2f) - 0.85f;
			float num3 = DistanceToSegment(P_0, P_1, -1.2f, -1.2f, 1.2f, -8f) - 0.85f;
			float num4 = DistanceToSegment(P_0, P_1, 1.2f, -8f, 7.5f, 7.5f) - 0.85f;
			return Mathf.Min(Mathf.Min(num, num2), Mathf.Min(num3, num4));
		}

		internal float M0068(float P_0, float P_1)
		{
			float num = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 8f) - 0.9f;
			float num2 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 2.2f) - 0.8f;
			float num3 = DistanceToSegment(P_0, P_1, -7.5f, 0.8f, -2.2f, 0f) - 0.8f;
			float num4 = DistanceToSegment(P_0, P_1, 7.5f, 0.8f, 2.2f, 0f) - 0.8f;
			float num5 = DistanceToSegment(P_0, P_1, 0f, -7.5f, 0f, -2.2f) - 0.8f;
			return Mathf.Min(Mathf.Min(num, num2), Mathf.Min(num3, Mathf.Min(num4, num5)));
		}

		internal float M0069(float P_0, float P_1)
		{
			float num = Mathf.Abs(P_0) - 4.3f;
			float num2 = Mathf.Abs(P_1) - 4.3f;
			return Mathf.Abs(RoundedBoxDistance(num, num2, 3.2f, 3.2f, 1.1f)) - 0.8f;
		}

		internal float M0070(float P_0, float P_1)
		{
			float num = DistanceToSegment(P_0, P_1, -8.5f, 5.5f, 8.5f, 5.5f) - 0.75f;
			float num2 = DistanceToSegment(P_0, P_1, -8.5f, 0f, 8.5f, 0f) - 0.75f;
			float num3 = DistanceToSegment(P_0, P_1, -8.5f, -5.5f, 8.5f, -5.5f) - 0.75f;
			float num4 = Mathf.Sqrt((P_0 - 3f) * (P_0 - 3f) + (P_1 - 5.5f) * (P_1 - 5.5f)) - 2.1f;
			float num5 = Mathf.Sqrt((P_0 + 3.2f) * (P_0 + 3.2f) + P_1 * P_1) - 2.1f;
			float num6 = Mathf.Sqrt((P_0 - 1.8f) * (P_0 - 1.8f) + (P_1 + 5.5f) * (P_1 + 5.5f)) - 2.1f;
			return Mathf.Min(Mathf.Min(num, Mathf.Min(num2, num3)), Mathf.Min(num4, Mathf.Min(num5, num6)));
		}

		internal float M0071(float P_0, float P_1)
		{
			float num = Mathf.Abs(Mathf.Sqrt((P_0 + 1.5f) * (P_0 + 1.5f) + (P_1 - 1.5f) * (P_1 - 1.5f)) - 5.2f) - 0.9f;
			float num2 = DistanceToSegment(P_0, P_1, 2.5f, -2.5f, 7.8f, -7.8f) - 0.95f;
			return Mathf.Min(num, num2);
		}

		internal float M0072(float P_0, float P_1)
		{
			float num = DistanceToSegment(P_0, P_1, -5.2f, -5.2f, 5.2f, 5.2f) - 0.95f;
			float num2 = DistanceToSegment(P_0, P_1, -5.2f, 5.2f, 5.2f, -5.2f) - 0.95f;
			return Mathf.Min(num, num2);
		}

		internal float M0073(float P_0, float P_1)
		{
			float num = LineDistance(P_0 - 1.5f, P_1 + 0.5f, 6.2f, 6.2f);
			float num2 = LineDistance(P_0 + 5.2f, P_1 - 4.8f, 2.8f, 2.8f);
			return Mathf.Min(num, num2);
		}

		internal float M0074(float P_0, float P_1)
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			float num = DistanceToSegment(P_0, P_1, 0f, -6.5f, -3.5f, 0.5f) - 1.2f;
			float num2 = DistanceToSegment(P_0, P_1, 0f, -6.5f, 3.5f, 0.5f) - 1.2f;
			float num3 = Vector2.Distance(new Vector2(P_0, P_1), new Vector2(0f, 1.8f)) - 4.4f;
			return Mathf.Min(Mathf.Min(num, num2), num3);
		}
	}

	public static Texture2D F0058;

	public static Texture2D F0059;

	public static Texture2D F0060;

	public static Texture2D F0061;

	public static Texture2D F0062;

	public static Texture2D F0063;

	public static Texture2D F0064;

	public static Texture2D F0065;

	public static Texture2D F0066;

	public static Texture2D F0067;

	public static Texture2D F0068;

	public static Texture2D F0069;

	public static Texture2D F0070;

	public static Texture2D F0071;

	public static Texture2D F0072;

	public static Texture2D cursorTexture;

	public static Texture2D F0074;

	public static Texture2D F0075;

	private static bool iconsBuilt;

	private static readonly Vector2[] F0077 = new Vector2[7]
	{
		new Vector2(3f, 3f),
		new Vector2(3f, 21.5f),
		new Vector2(7.6f, 17.1f),
		new Vector2(10.7f, 24f),
		new Vector2(13.3f, 22.8f),
		new Vector2(10.2f, 16f),
		new Vector2(16.2f, 16f)
	};

	public static void BuildIcons()
	{
		if (iconsBuilt)
		{
			return;
		}
		iconsBuilt = true;
		F0058 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(P_0);
			float num2 = Mathf.Abs(P_1);
			float num3 = (num + num2) * 0.7071f - 6.8f;
			float num4 = (num + num2) * 0.7071f - 3.4f;
			float num5 = Mathf.Max(num3, 0f - num4);
			float num6 = Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 1.7f;
			return Mathf.Min(num5, num6);
		});
		F0059 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = 13.5f;
			float num2 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + (P_1 + 8.2f) * (P_1 + 8.2f)) - num) - 0.85f;
			float num3 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + (P_1 - 8.2f) * (P_1 - 8.2f)) - num) - 0.85f;
			float num4 = Mathf.Max(Mathf.Abs(P_0) - 9.2f, Mathf.Abs(P_1) - 5.6f);
			float num5 = Mathf.Max(Mathf.Min(num2, num3), num4);
			float num6 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 2.5f) - 0.85f;
			float num7 = Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 0.9f;
			return Mathf.Min(num5, Mathf.Min(num6, num7));
		});
		F0060 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(P_0);
			float num2 = DistanceToSegment(num, P_1, 0f, 7.6f, 8.2f, 3.2f) - 0.8f;
			float num3 = DistanceToSegment(num, P_1, 8.2f, 3.2f, 0f, -1.2f) - 0.8f;
			float num4 = DistanceToSegment(num, P_1, 8.2f, -1f, 0f, -5.2f) - 0.8f;
			float num5 = DistanceToSegment(num, P_1, 8.2f, -4.6f, 0f, -8.8f) - 0.8f;
			return Mathf.Min(Mathf.Min(num2, num3), Mathf.Min(num4, num5));
		});
		F0066 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(RoundedBoxDistance(P_0, P_1, 8.2f, 6.8f, 1.4f)) - 0.8f;
			float num2 = DistanceToSegment(P_0, P_1, -2.7f, -6.5f, -2.7f, 6.5f) - 0.7f;
			float num3 = DistanceToSegment(P_0, P_1, 2.7f, -6.5f, 2.7f, 6.5f) - 0.7f;
			return Mathf.Min(num, Mathf.Min(num2, num3));
		});
		F0061 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(RoundedBoxDistance(P_0, P_1 + 1f, 8.2f, 5.6f, 2f)) - 0.85f;
			float num2 = DistanceToSegment(P_0, P_1, -3.2f, 4.8f, 3.2f, 4.8f) - 1.2f;
			float num3 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + (P_1 + 1f) * (P_1 + 1f)) - 2.8f) - 0.85f;
			return Mathf.Min(Mathf.Min(num, num2), num3);
		});
		F0062 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 6.8f) - 0.85f;
			float num2 = DistanceToSegment(P_0, P_1, -9.5f, 0f, -4.2f, 0f) - 0.85f;
			float num3 = DistanceToSegment(P_0, P_1, 4.2f, 0f, 9.5f, 0f) - 0.85f;
			float num4 = DistanceToSegment(P_0, P_1, 0f, -9.5f, 0f, -4.2f) - 0.85f;
			float num5 = DistanceToSegment(P_0, P_1, 0f, 4.2f, 0f, 9.5f) - 0.85f;
			float num6 = Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 1.1f;
			return Mathf.Min(num, Mathf.Min(num6, Mathf.Min(Mathf.Min(num2, num3), Mathf.Min(num4, num5))));
		});
		F0063 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(P_0);
			float num2 = DistanceToSegment(num, P_1, 0f, 8.2f, 7.2f, 5.8f) - 0.85f;
			float num3 = DistanceToSegment(num, P_1, 7.2f, 5.8f, 6.4f, -0.5f) - 0.85f;
			float num4 = DistanceToSegment(num, P_1, 6.4f, -0.5f, 0f, -8.5f) - 0.85f;
			float num5 = DistanceToSegment(P_0, P_1, 0f, -4.2f, 0f, 4.2f) - 0.75f;
			return Mathf.Min(Mathf.Min(num2, num3), Mathf.Min(num4, num5));
		});
		F0064 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 8f) - 0.8f;
			float num2 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 4.2f) - 0.75f;
			float num3 = DistanceToSegment(P_0, P_1, 0f, 0f, 5.6f, 5.6f) - 0.85f;
			float num4 = Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 1.3f;
			return Mathf.Min(Mathf.Min(num, num2), Mathf.Min(num3, num4));
		});
		F0065 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 3.8f) - 0.85f;
			float num2 = 100f;
			for (int i = 0; i < 8; i++)
			{
				float num3 = (float)i * (float)Math.PI * 0.25f;
				float num4 = Mathf.Cos(num3);
				float num5 = Mathf.Sin(num3);
				num2 = Mathf.Min(num2, DistanceToSegment(P_0, P_1, num4 * 6.2f, num5 * 6.2f, num4 * 8.8f, num5 * 8.8f) - 0.8f);
			}
			return Mathf.Min(num, num2);
		});
		F0067 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = DistanceToSegment(P_0, P_1, 7.5f, 7.5f, -8f, 1.2f) - 0.85f;
			float num2 = DistanceToSegment(P_0, P_1, -8f, 1.2f, -1.2f, -1.2f) - 0.85f;
			float num3 = DistanceToSegment(P_0, P_1, -1.2f, -1.2f, 1.2f, -8f) - 0.85f;
			float num4 = DistanceToSegment(P_0, P_1, 1.2f, -8f, 7.5f, 7.5f) - 0.85f;
			return Mathf.Min(Mathf.Min(num, num2), Mathf.Min(num3, num4));
		});
		F0068 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 8f) - 0.9f;
			float num2 = Mathf.Abs(Mathf.Sqrt(P_0 * P_0 + P_1 * P_1) - 2.2f) - 0.8f;
			float num3 = DistanceToSegment(P_0, P_1, -7.5f, 0.8f, -2.2f, 0f) - 0.8f;
			float num4 = DistanceToSegment(P_0, P_1, 7.5f, 0.8f, 2.2f, 0f) - 0.8f;
			float num5 = DistanceToSegment(P_0, P_1, 0f, -7.5f, 0f, -2.2f) - 0.8f;
			return Mathf.Min(Mathf.Min(num, num2), Mathf.Min(num3, Mathf.Min(num4, num5)));
		});
		F0069 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(P_0) - 4.3f;
			float num2 = Mathf.Abs(P_1) - 4.3f;
			return Mathf.Abs(RoundedBoxDistance(num, num2, 3.2f, 3.2f, 1.1f)) - 0.8f;
		});
		F0070 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = DistanceToSegment(P_0, P_1, -8.5f, 5.5f, 8.5f, 5.5f) - 0.75f;
			float num2 = DistanceToSegment(P_0, P_1, -8.5f, 0f, 8.5f, 0f) - 0.75f;
			float num3 = DistanceToSegment(P_0, P_1, -8.5f, -5.5f, 8.5f, -5.5f) - 0.75f;
			float num4 = Mathf.Sqrt((P_0 - 3f) * (P_0 - 3f) + (P_1 - 5.5f) * (P_1 - 5.5f)) - 2.1f;
			float num5 = Mathf.Sqrt((P_0 + 3.2f) * (P_0 + 3.2f) + P_1 * P_1) - 2.1f;
			float num6 = Mathf.Sqrt((P_0 - 1.8f) * (P_0 - 1.8f) + (P_1 + 5.5f) * (P_1 + 5.5f)) - 2.1f;
			return Mathf.Min(Mathf.Min(num, Mathf.Min(num2, num3)), Mathf.Min(num4, Mathf.Min(num5, num6)));
		});
		F0071 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = Mathf.Abs(Mathf.Sqrt((P_0 + 1.5f) * (P_0 + 1.5f) + (P_1 - 1.5f) * (P_1 - 1.5f)) - 5.2f) - 0.9f;
			float num2 = DistanceToSegment(P_0, P_1, 2.5f, -2.5f, 7.8f, -7.8f) - 0.95f;
			return Mathf.Min(num, num2);
		});
		F0072 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = DistanceToSegment(P_0, P_1, -5.2f, -5.2f, 5.2f, 5.2f) - 0.95f;
			float num2 = DistanceToSegment(P_0, P_1, -5.2f, 5.2f, 5.2f, -5.2f) - 0.95f;
			return Mathf.Min(num, num2);
		});
		F0074 = BuildSdfIcon((float P_0, float P_1) =>
		{
			float num = LineDistance(P_0 - 1.5f, P_1 + 0.5f, 6.2f, 6.2f);
			float num2 = LineDistance(P_0 + 5.2f, P_1 - 4.8f, 2.8f, 2.8f);
			return Mathf.Min(num, num2);
		});
		F0075 = BuildSdfIcon((float P_0, float P_1) =>
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			float num = DistanceToSegment(P_0, P_1, 0f, -6.5f, -3.5f, 0.5f) - 1.2f;
			float num2 = DistanceToSegment(P_0, P_1, 0f, -6.5f, 3.5f, 0.5f) - 1.2f;
			float num3 = Vector2.Distance(new Vector2(P_0, P_1), new Vector2(0f, 1.8f)) - 4.4f;
			return Mathf.Min(Mathf.Min(num, num2), num3);
		});
		cursorTexture = BuildCursorTexture();
	}

	private static Texture2D BuildSdfIcon(T0017 P_0)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(24, 24, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		float num = 0.0625f;
		for (int i = 0; i < 24; i++)
		{
			for (int j = 0; j < 24; j++)
			{
				float num2 = 0f;
				for (int k = 0; k < 4; k++)
				{
					float num3 = (float)i + ((float)k + 0.5f) / 4f - 12f;
					for (int l = 0; l < 4; l++)
					{
						float num4 = (float)j + ((float)l + 0.5f) / 4f - 12f;
						float num5 = P_0(num4, num3);
						num2 += Mathf.Clamp01(0.35f - num5);
					}
				}
				val.SetPixel(j, i, new Color(1f, 1f, 1f, num2 * num));
			}
		}
		val.Apply();
		return val;
	}

	private static float DistanceToSegment(float P_0, float P_1, float P_2, float P_3, float P_4, float P_5)
	{
		float num = P_0 - P_2;
		float num2 = P_1 - P_3;
		float num3 = P_4 - P_2;
		float num4 = P_5 - P_3;
		float num5 = Mathf.Clamp01((num * num3 + num2 * num4) / (num3 * num3 + num4 * num4));
		float num6 = num - num3 * num5;
		float num7 = num2 - num4 * num5;
		return Mathf.Sqrt(num6 * num6 + num7 * num7);
	}

	private static float RoundedBoxDistance(float P_0, float P_1, float P_2, float P_3, float P_4)
	{
		float num = Mathf.Abs(P_0) - P_2 + P_4;
		float num2 = Mathf.Abs(P_1) - P_3 + P_4;
		return Mathf.Sqrt(Mathf.Max(num, 0f) * Mathf.Max(num, 0f) + Mathf.Max(num2, 0f) * Mathf.Max(num2, 0f)) + Mathf.Min(Mathf.Max(num, num2), 0f) - P_4;
	}

	private static float LineDistance(float P_0, float P_1, float P_2, float P_3)
	{
		float num = Mathf.Max(0.1f, P_2);
		float num2 = Mathf.Max(0.1f, P_3);
		return (Mathf.Abs(P_0) * num2 + Mathf.Abs(P_1) * num - num * num2) / Mathf.Sqrt(num * num + num2 * num2);
	}

	private static float PolygonDistance(float P_0, float P_1)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		int num = F0077.Length;
		float num2 = float.MaxValue;
		float num3 = 1f;
		int num4 = 0;
		int num5 = num - 1;
		while (num4 < num)
		{
			Vector2 val = F0077[num4];
			Vector2 val2 = F0077[num5];
			float num6 = val2.x - val.x;
			float num7 = val2.y - val.y;
			float num8 = P_0 - val.x;
			float num9 = P_1 - val.y;
			float num10 = Mathf.Clamp01((num8 * num6 + num9 * num7) / (num6 * num6 + num7 * num7));
			float num11 = num8 - num6 * num10;
			float num12 = num9 - num7 * num10;
			float num13 = num11 * num11 + num12 * num12;
			if (num13 < num2)
			{
				num2 = num13;
			}
			if (val.y > P_1 != val2.y > P_1 && P_0 < num6 * (P_1 - val.y) / num7 + val.x)
			{
				num3 = 0f - num3;
			}
			num5 = num4++;
		}
		return num3 * Mathf.Sqrt(num2);
	}

	private static Texture2D BuildCursorTexture()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(32, 32, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color val2 = Color32.op_Implicit(new Color32((byte)14, (byte)14, (byte)18, byte.MaxValue));
		float num = 0.0625f;
		for (int i = 0; i < 32; i++)
		{
			for (int j = 0; j < 32; j++)
			{
				float num2 = 0f;
				float num3 = 0f;
				float num4 = 0f;
				float num5 = 0f;
				for (int k = 0; k < 4; k++)
				{
					float num6 = (float)(31 - i) + ((float)k + 0.5f) / 4f;
					for (int l = 0; l < 4; l++)
					{
						float num7 = (float)j + ((float)l + 0.5f) / 4f;
						float num8 = PolygonDistance(num7 - 1f, num6 - 1.6f);
						float num9 = Mathf.Clamp01(1f - (num8 + 0.4f) / 2.6f);
						num9 = num9 * num9 * 0.45f;
						float num10 = PolygonDistance(num7, num6);
						float num11 = Mathf.Clamp01(1.25f - num10);
						float num12 = Mathf.Clamp01(0.15f - num10);
						float num13 = 0f;
						float num14 = 0f;
						float num15 = 0f;
						float num16 = num9;
						num13 = val2.r * num11 + num13 * (1f - num11);
						num14 = val2.g * num11 + num14 * (1f - num11);
						num15 = val2.b * num11 + num15 * (1f - num11);
						num16 = num11 + num16 * (1f - num11);
						num13 = 1f * num12 + num13 * (1f - num12);
						num14 = 1f * num12 + num14 * (1f - num12);
						num15 = 1f * num12 + num15 * (1f - num12);
						num16 = num12 + num16 * (1f - num12);
						num2 += num13;
						num3 += num14;
						num4 += num15;
						num5 += num16;
					}
				}
				num5 *= num;
				if (num5 <= 0.001f)
				{
					val.SetPixel(j, i, Color.clear);
					continue;
				}
				float num17 = 1f / (num5 * 4f * 4f);
				val.SetPixel(j, i, new Color(Mathf.Clamp01(num2 * num17), Mathf.Clamp01(num3 * num17), Mathf.Clamp01(num4 * num17), Mathf.Clamp01(num5)));
			}
		}
		val.Apply();
		return val;
	}

	public static void DestroyIcons()
	{
		DestroyTexture(ref F0058);
		DestroyTexture(ref F0059);
		DestroyTexture(ref F0060);
		DestroyTexture(ref F0061);
		DestroyTexture(ref F0062);
		DestroyTexture(ref F0063);
		DestroyTexture(ref F0064);
		DestroyTexture(ref F0065);
		DestroyTexture(ref F0066);
		DestroyTexture(ref F0067);
		DestroyTexture(ref F0068);
		DestroyTexture(ref F0069);
		DestroyTexture(ref F0070);
		DestroyTexture(ref F0071);
		DestroyTexture(ref F0072);
		DestroyTexture(ref cursorTexture);
		DestroyTexture(ref F0074);
		DestroyTexture(ref F0075);
		iconsBuilt = false;
	}

	private static void DestroyTexture(ref Texture2D P_0)
	{
		if ((Object)(object)P_0 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0);
			P_0 = null;
		}
	}

	static UiTextureLibrary()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
	}
}
