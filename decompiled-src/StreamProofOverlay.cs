using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

public sealed class StreamProofOverlay : IDisposable
{
	private delegate IntPtr T0174(IntPtr P_0, uint P_1, IntPtr P_2, IntPtr P_3);

	private delegate bool T0175(IntPtr P_0, IntPtr P_1);

	private struct T0176
	{
		public int X;

		public int Y;
	}

	private struct T0177
	{
		public int cxLeftWidth;

		public int cxRightWidth;

		public int cyTopHeight;

		public int cyBottomHeight;
	}

	private struct T0178
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct T0179
	{
		public IntPtr hwnd;

		public uint message;

		public IntPtr wParam;

		public IntPtr lParam;

		public uint time;

		public T0176 pt;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct T0180
	{
		public uint cbSize;

		public uint style;

		public T0174 lpfnWndProc;

		public int cbClsExtra;

		public int cbWndExtra;

		public IntPtr hInstance;

		public IntPtr hIcon;

		public IntPtr hCursor;

		public IntPtr hbrBackground;

		public string lpszMenuName;

		public string lpszClassName;

		public IntPtr hIconSm;
	}

	private struct T0181
	{
		public uint biSize;

		public int biWidth;

		public int biHeight;

		public ushort biPlanes;

		public ushort biBitCount;

		public uint biCompression;

		public uint biSizeImage;

		public int biXPelsPerMeter;

		public int biYPelsPerMeter;

		public uint biClrUsed;

		public uint biClrImportant;
	}

	private struct T0182
	{
		public T0181 bmiHeader;

		public uint bmiColors;
	}

	[CompilerGenerated]
	private sealed class T0183
	{
		public StreamProofOverlay F1874;

		public int F1875;

		public int F1876;

		public bool F1877;

		internal void M2185(AsyncGPUReadbackRequest P_0)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			F1874.M2171(P_0, F1875, F1876, F1877);
		}
	}

	[CompilerGenerated]
	private sealed class T0184
	{
		public StreamProofOverlay F1878;

		public uint F1879;

		public StringBuilder F1880;

		public int F1881;

		public IntPtr F1882;

		internal bool M2186(IntPtr P_0, IntPtr P_1)
		{
			if (P_0 == F1878.F1848 || !IsWindowVisible(P_0))
			{
				return true;
			}
			GetWindowThreadProcessId(P_0, out var num);
			if (num != F1879)
			{
				return true;
			}
			F1880.Length = 0;
			GetClassNameW(P_0, F1880, F1880.Capacity);
			string text = F1880.ToString();
			if (text.StartsWith("ThojyyStreamOverlay", StringComparison.Ordinal))
			{
				return true;
			}
			if (string.Equals(text, "UnityWndClass", StringComparison.Ordinal))
			{
				F1878.F1847 = P_0;
				return false;
			}
			if (GetClientRect(P_0, out var t))
			{
				int num2 = Math.Max(0, t.Right - t.Left) * Math.Max(0, t.Bottom - t.Top);
				if (num2 > F1881)
				{
					F1881 = num2;
					F1882 = P_0;
				}
			}
			return true;
		}
	}

	public static readonly string[] F1809 = new string[2] { "Hardware Overlay (Stream Proof)", "Hide Locally (Panic)" };

	private const int F1810 = int.MinValue;

	private const int F1811 = 268435456;

	private const int F1812 = 8;

	private const int F1813 = 32;

	private const int F1814 = 128;

	private const int F1815 = 524288;

	private const int F1816 = 134217728;

	private const uint F1817 = 0u;

	private const uint F1818 = 1u;

	private const uint F1819 = 17u;

	private const int F1820 = 0;

	private const int F1821 = 4;

	private const uint F1822 = 1u;

	private const uint F1823 = 2u;

	private const uint F1824 = 16u;

	private const uint F1825 = 64u;

	private const uint F1826 = 1024u;

	private const uint F1827 = 2u;

	private const uint F1828 = 13369376u;

	private const uint F1829 = 1u;

	private const uint F1830 = 2u;

	private const uint F1831 = 18u;

	private const uint F1832 = 20u;

	private const uint F1833 = 33u;

	private const uint F1834 = 132u;

	private static readonly IntPtr F1835 = new IntPtr(-1);

	private static readonly IntPtr F1836 = new IntPtr(3);

	private static readonly IntPtr F1837 = new IntPtr(-1);

	private static readonly byte[] F1838 = M2166();

	private readonly object F1839 = new object();

	private readonly AutoResetEvent F1840 = new AutoResetEvent(initialState: false);

	private readonly ManualResetEvent F1841 = new ManualResetEvent(initialState: false);

	private Thread F1842;

	private volatile bool F1843;

	private volatile bool F1844;

	private volatile bool F1845;

	private volatile string F1846 = "Standby";

	private IntPtr F1847;

	private IntPtr F1848;

	private T0174 F1849;

	private volatile int F1850;

	private volatile int F1851;

	private volatile int F1852 = 1280;

	private volatile int F1853 = 720;

	private volatile bool F1854 = true;

	private RenderTexture F1855;

	private RenderTexture F1856;

	private Material F1857;

	private bool F1858;

	private int F1859;

	private float F1860;

	private bool F1861;

	private bool F1862 = true;

	private bool F1863 = true;

	private bool F1864;

	private int F1865;

	private int[] F1866;

	private int[] F1867;

	private int F1868;

	private int F1869;

	private bool F1870;

	private bool F1871;

	private bool F1872 = true;

	private uint F1873;

	public bool IsHealthy => F1844;

	public bool IsFullCaptureExcluded => F1845;

	public string StatusLabel => F1846;

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern ushort RegisterClassExW(ref T0180 P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool UnregisterClassW(string P_0, IntPtr P_1);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CreateWindowExW(int P_0, string P_1, string P_2, int P_3, int P_4, int P_5, int P_6, int P_7, IntPtr P_8, IntPtr P_9, IntPtr P_10, IntPtr P_11);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool DestroyWindow(IntPtr P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr DefWindowProcW(IntPtr P_0, uint P_1, IntPtr P_2, IntPtr P_3);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr P_0, int P_1);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(IntPtr P_0, IntPtr P_1, int P_2, int P_3, int P_4, int P_5, uint P_6);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowDisplayAffinity(IntPtr P_0, uint P_1);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool GetWindowDisplayAffinity(IntPtr P_0, out uint P_1);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetLayeredWindowAttributes(IntPtr P_0, uint P_1, byte P_2, uint P_3);

	[DllImport("dwmapi.dll")]
	private static extern int DwmExtendFrameIntoClientArea(IntPtr P_0, ref T0177 P_1);

	[DllImport("gdi32.dll", SetLastError = true)]
	private static extern bool BitBlt(IntPtr P_0, int P_1, int P_2, int P_3, int P_4, IntPtr P_5, int P_6, int P_7, uint P_8);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern bool PeekMessageW(out T0179 P_0, IntPtr P_1, uint P_2, uint P_3, uint P_4);

	[DllImport("user32.dll")]
	private static extern bool TranslateMessage(ref T0179 P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr DispatchMessageW(ref T0179 P_0);

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(T0175 P_0, IntPtr P_1);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr P_0, out uint P_1);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(IntPtr P_0);

	[DllImport("user32.dll")]
	private static extern bool IsWindow(IntPtr P_0);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(IntPtr P_0);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetClassNameW(IntPtr P_0, StringBuilder P_1, int P_2);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(IntPtr P_0, out T0178 P_1);

	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(IntPtr P_0, ref T0176 P_1);

	[DllImport("user32.dll")]
	private static extern IntPtr GetDC(IntPtr P_0);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(IntPtr P_0, IntPtr P_1);

	[DllImport("gdi32.dll", SetLastError = true)]
	private static extern IntPtr CreateCompatibleDC(IntPtr P_0);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(IntPtr P_0);

	[DllImport("gdi32.dll", SetLastError = true)]
	private static extern IntPtr CreateDIBSection(IntPtr P_0, ref T0182 P_1, uint P_2, out IntPtr P_3, IntPtr P_4, uint P_5);

	[DllImport("gdi32.dll")]
	private static extern IntPtr SelectObject(IntPtr P_0, IntPtr P_1);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(IntPtr P_0);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr GetModuleHandleW(string P_0);

	[DllImport("kernel32.dll")]
	private static extern uint GetCurrentProcessId();

	private static byte[] M2166()
	{
		byte[] array = new byte[256];
		array[0] = 0;
		for (int i = 1; i < 256; i++)
		{
			int num = (int)Math.Round(Math.Sqrt((double)i / 255.0) * 255.0);
			array[i] = (byte)((num > 255) ? 255u : ((uint)num));
		}
		return array;
	}

	public void TickOverlayWindow(CheatConfig P_0)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || !P_0.StreamSafeMode || P_0.StreamProofMode != 0 || P_0.PanicActive || P_0.CleanScreenMode || P_0.AntiSpyHideOverlay)
		{
			if (P_0 != null)
			{
				P_0.StreamOverlayHealthy = false;
			}
			if (F1842 != null)
			{
				M2181();
			}
			M2176();
			if (F1861)
			{
				F1861 = false;
			}
			F1846 = ((P_0 != null && P_0.StreamSafeMode && P_0.StreamProofMode == 1) ? "Local Hide Active" : "Standby");
			return;
		}
		if ((int)Screen.fullScreenMode == 0)
		{
			Screen.fullScreenMode = (FullScreenMode)1;
			F1861 = true;
		}
		M2178();
		M2179();
		if (F1842 == null || !F1842.IsAlive)
		{
			M2180();
		}
		if (P_0 != null)
		{
			P_0.StreamOverlayHealthy = F1844;
		}
	}

	public int BeginOverlayFrame(int P_0, int P_1)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (!F1844 || P_0 < 64 || P_1 < 64)
		{
			return 0;
		}
		if (!F1854)
		{
			F1840.Set();
			return 2;
		}
		float unscaledTime = Time.unscaledTime;
		if (F1859 >= 1 || unscaledTime - F1860 < 0.0085f)
		{
			return 2;
		}
		M2175(P_0, P_1);
		if ((Object)(object)F1855 == (Object)null)
		{
			return 0;
		}
		F1856 = RenderTexture.active;
		RenderTexture.active = F1855;
		GL.Clear(true, true, Color.clear);
		GUI.BeginClip(new Rect(0f, 0f, (float)P_0, (float)P_1));
		F1858 = true;
		return 1;
	}

	public void EndOverlayFrame()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (!F1858)
		{
			return;
		}
		F1858 = false;
		try
		{
			GraphicsDraw.EndGl();
			if (!F1871)
			{
				M2170();
			}
		}
		catch
		{
		}
		finally
		{
			try
			{
				GUI.EndClip();
			}
			catch
			{
			}
			RenderTexture.active = F1856;
			F1856 = null;
		}
		if ((Object)(object)F1855 != (Object)null && F1863 && SystemInfo.supportsAsyncGPUReadback && !F1864)
		{
			Interlocked.Increment(ref F1859);
			F1860 = Time.unscaledTime;
			int F1875 = ((Texture)F1855).width;
			int F1876 = ((Texture)F1855).height;
			bool F1877 = F1862;
			TextureFormat val = (TextureFormat)(F1877 ? 14 : 4);
			AsyncGPUReadback.Request((Texture)(object)F1855, 0, val, (Action<AsyncGPUReadbackRequest>)((AsyncGPUReadbackRequest P_0) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				M2171(P_0, F1875, F1876, F1877);
			}));
		}
		else if ((Object)(object)F1855 != (Object)null && F1863 && Time.unscaledTime - F1860 >= 0.035f)
		{
			F1860 = Time.unscaledTime;
			M2172(F1855);
		}
	}

	private void M2170()
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		if ((Object)(object)F1857 == (Object)null)
		{
			Shader val = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
			if ((Object)(object)val != (Object)null)
			{
				F1857 = new Material(val)
				{
					hideFlags = (HideFlags)61
				};
				F1857.SetInt("_SrcBlend", 1);
				F1857.SetInt("_DstBlend", 0);
				F1857.SetInt("_Cull", 0);
				F1857.SetInt("_ZWrite", 0);
				F1857.SetInt("_ZTest", 8);
			}
		}
		if (!((Object)(object)F1857 == (Object)null) && !((Object)(object)F1855 == (Object)null))
		{
			F1857.SetPass(0);
			GL.PushMatrix();
			GL.LoadPixelMatrix(0f, (float)((Texture)F1855).width, (float)((Texture)F1855).height, 0f);
			GL.Begin(7);
			GL.Color(Color32.op_Implicit(new Color32((byte)2, (byte)4, (byte)6, (byte)5)));
			GL.Vertex3(0f, 0f, 0f);
			GL.Vertex3(1f, 0f, 0f);
			GL.Vertex3(1f, 1f, 0f);
			GL.Vertex3(0f, 1f, 0f);
			GL.End();
			GL.PopMatrix();
		}
	}

	private void M2171(AsyncGPUReadbackRequest P_0, int P_1, int P_2, bool P_3)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		Interlocked.Decrement(ref F1859);
		if (P_0.hasError)
		{
			if (++F1865 >= 2)
			{
				F1864 = true;
			}
			return;
		}
		F1865 = 0;
		if (F1843 || P_1 <= 0 || P_2 <= 0)
		{
			return;
		}
		try
		{
			NativeArray<int> data = P_0.GetData<int>(0);
			int num = P_1 * P_2;
			if (!data.IsCreated || data.Length < num)
			{
				return;
			}
			lock (F1839)
			{
				if (F1866 == null || F1866.Length != num)
				{
					F1866 = new int[num];
				}
				if (P_3)
				{
					if (data.Length == num)
					{
						data.CopyTo(F1866);
					}
					else
					{
						NativeArray<int>.Copy(data, 0, F1866, 0, num);
					}
				}
				else
				{
					for (int i = 0; i < num; i++)
					{
						int num2 = data[i];
						F1866[i] = ((num2 & 0xFF0000) >> 16) | (num2 & -16711936) | ((num2 & 0xFF) << 16);
					}
				}
				M2173(F1866, P_1, P_2);
				F1868 = P_1;
				F1869 = P_2;
				F1870 = true;
			}
			F1840.Set();
		}
		catch
		{
		}
	}

	private void M2172(RenderTexture P_0)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		RenderTexture active = RenderTexture.active;
		Texture2D val = null;
		try
		{
			int width = ((Texture)P_0).width;
			int height = ((Texture)P_0).height;
			val = new Texture2D(width, height, (TextureFormat)(F1862 ? 14 : 4), false, true);
			RenderTexture.active = P_0;
			val.ReadPixels(new Rect(0f, 0f, (float)width, (float)height), 0, 0, false);
			Color32[] pixels = val.GetPixels32();
			int num = width * height;
			lock (F1839)
			{
				if (F1866 == null || F1866.Length != num)
				{
					F1866 = new int[num];
				}
				for (int i = 0; i < num; i++)
				{
					Color32 val2 = pixels[i];
					F1866[i] = val2.b | (val2.g << 8) | (val2.r << 16) | (val2.a << 24);
				}
				M2173(F1866, width, height);
				F1868 = width;
				F1869 = height;
				F1870 = true;
			}
			F1840.Set();
		}
		catch
		{
		}
		finally
		{
			RenderTexture.active = active;
			if ((Object)(object)val != (Object)null)
			{
				Object.Destroy((Object)(object)val);
			}
		}
	}

	private void M2173(int[] P_0, int P_1, int P_2)
	{
		if (!F1871 && P_0 != null && P_0.Length >= P_1 * P_2)
		{
			bool flag = M2174(P_0[0]);
			bool flag2 = M2174(P_0[(P_2 - 1) * P_1]);
			if (flag && !flag2)
			{
				F1872 = true;
				F1871 = true;
				P_0[0] = 0;
			}
			else if (flag2 && !flag)
			{
				F1872 = false;
				F1871 = true;
				P_0[(P_2 - 1) * P_1] = 0;
			}
			else
			{
				F1872 = SystemInfo.graphicsUVStartsAtTop;
			}
		}
	}

	private static bool M2174(int P_0)
	{
		int num = P_0 & 0xFF;
		int num2 = (P_0 >> 8) & 0xFF;
		int num3 = (P_0 >> 16) & 0xFF;
		int num4 = (P_0 >> 24) & 0xFF;
		if (num4 >= 3 && num4 <= 8 && num >= 4 && num <= 9 && num2 >= 2 && num2 <= 7)
		{
			return num3 <= 5;
		}
		return false;
	}

	private void M2175(int P_0, int P_1)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F1855 != (Object)null && (((Texture)F1855).width != P_0 || ((Texture)F1855).height != P_1 || !F1855.IsCreated()))
		{
			F1855.Release();
			Object.Destroy((Object)(object)F1855);
			F1855 = null;
			F1871 = false;
		}
		if ((Object)(object)F1855 == (Object)null)
		{
			F1872 = SystemInfo.graphicsUVStartsAtTop;
			F1871 = false;
			F1865 = 0;
			bool flag = SystemInfo.IsFormatSupported((GraphicsFormat)59, (FormatUsage)9);
			RenderTextureFormat val = (RenderTextureFormat)(flag ? 20 : 0);
			F1862 = flag;
			F1855 = new RenderTexture(P_0, P_1, 0, val, (RenderTextureReadWrite)1)
			{
				name = "ThojyyStreamProofRT",
				antiAliasing = 1,
				filterMode = (FilterMode)0,
				hideFlags = (HideFlags)61
			};
			F1855.Create();
			F1863 = F1855.IsCreated() && SystemInfo.IsFormatSupported(F1855.graphicsFormat, (FormatUsage)9);
		}
	}

	private void M2176()
	{
		F1871 = false;
		if (F1855 != null || F1857 != null)
		{
			M2177();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void M2177()
	{
		if (F1855 != null)
		{
			if ((Object)(object)F1855 != (Object)null)
			{
				F1855.Release();
				Object.Destroy((Object)(object)F1855);
			}
			F1855 = null;
		}
		if (F1857 != null)
		{
			if ((Object)(object)F1857 != (Object)null)
			{
				Object.Destroy((Object)(object)F1857);
			}
			F1857 = null;
		}
	}

	private void M2178()
	{
		if (F1847 != IntPtr.Zero && IsWindow(F1847))
		{
			return;
		}
		F1847 = IntPtr.Zero;
		uint F1879 = GetCurrentProcessId();
		IntPtr F1882 = IntPtr.Zero;
		int F1883 = 0;
		StringBuilder F1884 = new StringBuilder(128);
		EnumWindows((IntPtr P_0, IntPtr P_1) =>
		{
			if (P_0 == F1848 || !IsWindowVisible(P_0))
			{
				return true;
			}
			GetWindowThreadProcessId(P_0, out var num);
			if (num != F1879)
			{
				return true;
			}
			F1884.Length = 0;
			GetClassNameW(P_0, F1884, F1884.Capacity);
			string text = F1884.ToString();
			if (text.StartsWith("ThojyyStreamOverlay", StringComparison.Ordinal))
			{
				return true;
			}
			if (string.Equals(text, "UnityWndClass", StringComparison.Ordinal))
			{
				F1847 = P_0;
				return false;
			}
			if (GetClientRect(P_0, out var t))
			{
				int num2 = Math.Max(0, t.Right - t.Left) * Math.Max(0, t.Bottom - t.Top);
				if (num2 > F1883)
				{
					F1883 = num2;
					F1882 = P_0;
				}
			}
			return true;
		}, IntPtr.Zero);
		if (F1847 == IntPtr.Zero)
		{
			F1847 = F1882;
		}
	}

	private void M2179()
	{
		if (F1847 == IntPtr.Zero || !IsWindow(F1847))
		{
			F1850 = 0;
			F1851 = 0;
			F1852 = Math.Max(64, Screen.width);
			F1853 = Math.Max(64, Screen.height);
			F1854 = Application.isFocused;
			return;
		}
		if (IsIconic(F1847) || !IsWindowVisible(F1847))
		{
			F1854 = false;
			return;
		}
		IntPtr foregroundWindow = GetForegroundWindow();
		bool flag = false;
		if (foregroundWindow == F1847 || foregroundWindow == F1848)
		{
			flag = true;
		}
		else if (foregroundWindow != IntPtr.Zero)
		{
			if (F1873 == 0)
			{
				F1873 = GetCurrentProcessId();
			}
			GetWindowThreadProcessId(foregroundWindow, out var num);
			flag = num == F1873;
		}
		F1854 = flag && Application.isFocused;
		if (GetClientRect(F1847, out var t))
		{
			int num2 = t.Right - t.Left;
			int num3 = t.Bottom - t.Top;
			if (num2 >= 64 && num3 >= 64)
			{
				T0176 t2 = new T0176
				{
					X = t.Left,
					Y = t.Top
				};
				ClientToScreen(F1847, ref t2);
				F1850 = t2.X;
				F1851 = t2.Y;
				F1852 = num2;
				F1853 = num3;
			}
		}
	}

	private void M2180()
	{
		M2181();
		F1843 = false;
		F1841.Reset();
		F1842 = new Thread(M2183)
		{
			Name = "ThojyyStreamProofWnd",
			IsBackground = true
		};
		F1842.SetApartmentState(ApartmentState.STA);
		F1842.Start();
		F1841.WaitOne(80);
	}

	private void M2181()
	{
		F1843 = true;
		F1844 = false;
		F1845 = false;
		F1840.Set();
		Thread f = F1842;
		F1842 = null;
		if (f != null && f.IsAlive)
		{
			try
			{
				f.Join(180);
			}
			catch
			{
			}
		}
	}

	private IntPtr M2182(IntPtr P_0, uint P_1, IntPtr P_2, IntPtr P_3)
	{
		return P_1 switch
		{
			132u => F1835, 
			33u => F1836, 
			20u => new IntPtr(1), 
			_ => DefWindowProcW(P_0, P_1, P_2, P_3), 
		};
	}

	private void M2183()
	{
		IntPtr moduleHandleW = GetModuleHandleW(null);
		string text = "ThojyyStreamOverlay_" + GetCurrentProcessId() + "_" + Environment.TickCount;
		F1849 = M2182;
		T0180 t = new T0180
		{
			cbSize = (uint)Marshal.SizeOf(typeof(T0180)),
			style = 0u,
			lpfnWndProc = F1849,
			hInstance = moduleHandleW,
			lpszClassName = text
		};
		ushort num = RegisterClassExW(ref t);
		int num2 = Math.Max(64, F1852);
		int num3 = Math.Max(64, F1853);
		IntPtr intPtr = CreateWindowExW(134742184, text, string.Empty, int.MinValue, F1850, F1851, num2, num3, IntPtr.Zero, IntPtr.Zero, moduleHandleW, IntPtr.Zero);
		if (intPtr == IntPtr.Zero)
		{
			F1844 = false;
			F1846 = "Win32 Window Failed";
			if (num != 0)
			{
				UnregisterClassW(text, moduleHandleW);
			}
			F1841.Set();
			return;
		}
		F1848 = intPtr;
		SetLayeredWindowAttributes(intPtr, 0u, byte.MaxValue, 2u);
		T0177 t2 = new T0177
		{
			cxLeftWidth = -1,
			cxRightWidth = -1,
			cyTopHeight = -1,
			cyBottomHeight = -1
		};
		DwmExtendFrameIntoClientArea(intPtr, ref t2);
		bool flag = SetWindowDisplayAffinity(intPtr, 17u);
		bool flag2 = false;
		if (!flag)
		{
			flag2 = SetWindowDisplayAffinity(intPtr, 1u);
		}
		if (GetWindowDisplayAffinity(intPtr, out var num4))
		{
			flag = num4 == 17;
			flag2 = num4 == 1;
		}
		F1845 = flag;
		F1844 = flag | flag2;
		ref string f = ref F1846;
		string text2;
		if (flag)
		{
			text2 = "WDA Hardware Stream-Proof";
		}
		else
		{
			text2 = (flag2 ? "WDA Monitor Protected" : "OS Affinity Rejected");
		}
		f = text2;
		IntPtr dC = GetDC(intPtr);
		IntPtr intPtr2 = CreateCompatibleDC(dC);
		IntPtr intPtr3 = IntPtr.Zero;
		IntPtr intPtr4 = IntPtr.Zero;
		IntPtr zero = IntPtr.Zero;
		int num5 = 0;
		int num6 = 0;
		int num7 = F1850;
		int num8 = F1851;
		int num9 = num2;
		int num10 = num3;
		int[] array = null;
		int[] array2 = null;
		int[] array3 = null;
		bool[] array4 = null;
		int num11 = Environment.TickCount;
		int val = 0;
		int val2 = -1;
		ShowWindow(intPtr, 4);
		bool flag3 = true;
		F1841.Set();
		try
		{
			while (!F1843)
			{
				T0179 t3;
				while (PeekMessageW(out t3, IntPtr.Zero, 0u, 0u, 1u))
				{
					if (t3.message == 18)
					{
						F1843 = true;
						break;
					}
					TranslateMessage(ref t3);
					DispatchMessageW(ref t3);
				}
				if (F1843)
				{
					break;
				}
				if (!F1854)
				{
					if (flag3)
					{
						ShowWindow(intPtr, 0);
						flag3 = false;
					}
					F1840.WaitOne(16);
					continue;
				}
				bool flag4 = false;
				if (!flag3)
				{
					num7 = F1850;
					num8 = F1851;
					num9 = Math.Max(64, F1852);
					num10 = Math.Max(64, F1853);
					ShowWindow(intPtr, 4);
					SetWindowPos(intPtr, F1837, num7, num8, num9, num10, 1104u);
					num11 = Environment.TickCount;
					flag3 = true;
					flag4 = true;
				}
				int num12 = 0;
				int num13 = 0;
				bool flag5 = false;
				bool flag6 = true;
				lock (F1839)
				{
					if (F1870 && F1866 != null && F1868 > 0 && F1869 > 0)
					{
						int num14 = F1868 * F1869;
						if (F1867 == null || F1867.Length != num14)
						{
							F1867 = new int[num14];
						}
						int[] f2 = F1867;
						F1867 = F1866;
						F1866 = f2;
						array = F1867;
						num12 = F1868;
						num13 = F1869;
						flag6 = F1872;
						F1870 = false;
						flag5 = true;
					}
				}
				if (flag5)
				{
					int f3 = F1850;
					int f4 = F1851;
					int tickCount = Environment.TickCount;
					if (num7 != f3 || num8 != f4 || num9 != num12 || num10 != num13)
					{
						num7 = f3;
						num8 = f4;
						num9 = num12;
						num10 = num13;
						SetWindowPos(intPtr, F1837, num7, num8, num9, num10, 1040u);
						num11 = tickCount;
					}
					else if (!flag4 && tickCount - num11 >= 350)
					{
						SetWindowPos(intPtr, F1837, 0, 0, 0, 0, 1043u);
						num11 = tickCount;
					}
					bool flag7 = false;
					if (intPtr3 == IntPtr.Zero || num5 != num12 || num6 != num13)
					{
						if (intPtr4 != IntPtr.Zero)
						{
							SelectObject(intPtr2, intPtr4);
							intPtr4 = IntPtr.Zero;
						}
						if (intPtr3 != IntPtr.Zero)
						{
							DeleteObject(intPtr3);
							intPtr3 = IntPtr.Zero;
						}
						T0182 t4 = new T0182
						{
							bmiHeader = 
							{
								biSize = (uint)Marshal.SizeOf(typeof(T0181)),
								biWidth = num12,
								biHeight = -num13,
								biPlanes = 1,
								biBitCount = 32,
								biCompression = 0u
							}
						};
						intPtr3 = CreateDIBSection(intPtr2, ref t4, 0u, out zero, IntPtr.Zero, 0u);
						if (intPtr3 != IntPtr.Zero)
						{
							intPtr4 = SelectObject(intPtr2, intPtr3);
							num5 = num12;
							num6 = num13;
							flag7 = true;
							array4 = new bool[num13];
							val = 0;
							val2 = num13 - 1;
						}
					}
					if (!(intPtr3 != IntPtr.Zero) || !(zero != IntPtr.Zero))
					{
						continue;
					}
					if (array2 == null || array2.Length < num12)
					{
						array2 = new int[num12];
					}
					if (array3 == null || array3.Length < num12)
					{
						array3 = new int[num12];
					}
					if (array4 == null || array4.Length != num13)
					{
						array4 = new bool[num13];
					}
					int num15 = num12 * 4;
					long num16 = zero.ToInt64();
					int num17 = num13;
					int num18 = -1;
					for (int i = 0; i < num13; i++)
					{
						int num19 = (flag6 ? i : (num13 - 1 - i)) * num12;
						bool flag8 = false;
						for (int j = 0; j < num12; j++)
						{
							if (array[num19 + j] != 0)
							{
								flag8 = true;
								break;
							}
						}
						if (flag8)
						{
							for (int k = 0; k < num12; k++)
							{
								int num20 = array[num19 + k];
								if (num20 == 0)
								{
									array2[k] = 0;
									continue;
								}
								int num21 = F1838[(num20 >> 24) & 0xFF];
								int num22 = (num20 >> 16) & 0xFF;
								int num23 = (num20 >> 8) & 0xFF;
								int num24 = num20 & 0xFF;
								if (num22 > num21)
								{
									num21 = num22;
								}
								if (num23 > num21)
								{
									num21 = num23;
								}
								if (num24 > num21)
								{
									num21 = num24;
								}
								array2[k] = (num20 & 0xFFFFFF) | (num21 << 24);
							}
							Marshal.Copy(array2, 0, new IntPtr(num16 + (long)i * (long)num15), num12);
							array4[i] = true;
							if (i < num17)
							{
								num17 = i;
							}
							num18 = i;
						}
						else if (array4[i] | flag7)
						{
							Marshal.Copy(array3, 0, new IntPtr(num16 + (long)i * (long)num15), num12);
							array4[i] = false;
						}
					}
					int num25 = Math.Min(num17, val);
					int num26 = Math.Max(num18, val2);
					if (flag7)
					{
						num25 = 0;
						num26 = num13 - 1;
					}
					if (num26 >= num25 && num25 >= 0 && num26 < num13)
					{
						BitBlt(dC, 0, num25, num12, num26 - num25 + 1, intPtr2, 0, num25, 13369376u);
					}
					val = num17;
					val2 = num18;
				}
				else
				{
					F1840.WaitOne(8);
				}
			}
		}
		finally
		{
			F1844 = false;
			F1845 = false;
			if (intPtr4 != IntPtr.Zero)
			{
				SelectObject(intPtr2, intPtr4);
			}
			if (intPtr3 != IntPtr.Zero)
			{
				DeleteObject(intPtr3);
			}
			if (intPtr2 != IntPtr.Zero)
			{
				DeleteDC(intPtr2);
			}
			if (dC != IntPtr.Zero)
			{
				ReleaseDC(intPtr, dC);
			}
			if (intPtr != IntPtr.Zero)
			{
				DestroyWindow(intPtr);
			}
			F1848 = IntPtr.Zero;
			if (num != 0)
			{
				UnregisterClassW(text, moduleHandleW);
			}
		}
	}

	public void Shutdown()
	{
		M2181();
		M2176();
	}

	public void Dispose()
	{
		Shutdown();
	}
}
