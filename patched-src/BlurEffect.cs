using SDG.Unturned;
using UnityEngine;

public sealed class BlurEffect
{
	internal sealed class T0149 : MonoBehaviour
	{
		public BlurEffect F1454;

		private void OnRenderImage(RenderTexture P_0, RenderTexture P_1)
		{
			if (F1454 != null)
			{
				F1454.M1630(P_0, P_1);
			}
			else
			{
				Graphics.Blit((Texture)(object)P_0, P_1);
			}
		}
	}

	private Camera F1443;

	private T0149 F1444;

	private RenderTexture F1445;

	private Texture2D F1446;

	private Material F1447;

	private float F1448 = 1f;

	private float F1449 = -1f;

	private int F1450 = -100;

	private float F1451 = -100f;

	private int F1452 = -1;

	private int F1453 = -1;

	public bool HasLiveBlur
	{
		get
		{
			if ((Object)(object)F1445 != (Object)null && F1445.IsCreated())
			{
				if (Time.frameCount - F1450 > 6)
				{
					return Time.realtimeSinceStartup - F1451 < 0.15f;
				}
				return true;
			}
			return false;
		}
	}

	public void M1629(bool P_0, float P_1)
	{
		F1448 = Mathf.Clamp(P_1, 0.2f, 1.8f);
		if (!P_0)
		{
			if ((Object)(object)F1444 != (Object)null && ((Behaviour)F1444).enabled)
			{
				((Behaviour)F1444).enabled = false;
			}
			return;
		}
		Camera val = (((Object)(object)MainCamera.instance != (Object)null) ? MainCamera.instance : Camera.main);
		if ((Object)(object)val == (Object)null || !((Behaviour)val).isActiveAndEnabled)
		{
			if ((Object)(object)F1444 != (Object)null && ((Behaviour)F1444).enabled)
			{
				((Behaviour)F1444).enabled = false;
			}
			return;
		}
		if ((Object)(object)F1443 != (Object)(object)val || (Object)(object)F1444 == (Object)null)
		{
			M1635();
			F1443 = val;
			F1444 = ((Component)val).gameObject.GetComponent<T0149>();
			if ((Object)(object)F1444 == (Object)null)
			{
				F1444 = ((Component)val).gameObject.AddComponent<T0149>();
				((Object)F1444).hideFlags = (HideFlags)61;
			}
			F1444.F1454 = this;
			F1450 = -100;
			F1451 = -100f;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		bool flag = (Object)(object)F1445 == (Object)null || !F1445.IsCreated() || F1452 != val.pixelWidth || F1453 != val.pixelHeight || Mathf.Abs(F1449 - F1448) > 0.02f || Time.frameCount - F1450 >= 3 || realtimeSinceStartup - F1451 >= 0.032f;
		if (((Behaviour)F1444).enabled != flag)
		{
			((Behaviour)F1444).enabled = flag;
		}
	}

	internal void M1630(RenderTexture P_0, RenderTexture P_1)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		if ((Object)(object)P_0 == (Object)null || ((Texture)P_0).width < 32 || ((Texture)P_0).height < 32)
		{
			Graphics.Blit((Texture)(object)P_0, P_1);
			return;
		}
		try
		{
			int num = Mathf.Max(64, ((Texture)P_0).width / 3);
			int num2 = Mathf.Max(64, ((Texture)P_0).height / 3);
			if ((Object)(object)F1445 != (Object)null && (((Texture)F1445).width != num || ((Texture)F1445).height != num2))
			{
				F1445.Release();
				Object.Destroy((Object)(object)F1445);
				F1445 = null;
			}
			if ((Object)(object)F1445 == (Object)null)
			{
				F1445 = new RenderTexture(num, num2, 0, (RenderTextureFormat)0)
				{
					name = "thojyy_frosted_blur_rt",
					filterMode = (FilterMode)1,
					wrapMode = (TextureWrapMode)1,
					hideFlags = (HideFlags)61
				};
				F1445.Create();
			}
			int num3 = Mathf.Max(32, ((Texture)P_0).width / 4);
			int num4 = Mathf.Max(32, ((Texture)P_0).height / 4);
			int num5 = ((F1448 >= 0.85f) ? 10 : 7);
			int num6 = Mathf.Max(20, ((Texture)P_0).width / num5);
			int num7 = Mathf.Max(20, ((Texture)P_0).height / num5);
			int num8;
			if (F1448 >= 1.25f)
			{
				num8 = 22;
			}
			else
			{
				num8 = ((F1448 >= 0.75f) ? 16 : 11);
			}
			int num9 = Mathf.Max(14, ((Texture)P_0).width / num8);
			int num10 = Mathf.Max(14, ((Texture)P_0).height / num8);
			RenderTexture temporary = RenderTexture.GetTemporary(num3, num4, 0, (RenderTextureFormat)0);
			RenderTexture temporary2 = RenderTexture.GetTemporary(num6, num7, 0, (RenderTextureFormat)0);
			RenderTexture temporary3 = RenderTexture.GetTemporary(num9, num10, 0, (RenderTextureFormat)0);
			((Texture)temporary).filterMode = (FilterMode)1;
			((Texture)temporary2).filterMode = (FilterMode)1;
			((Texture)temporary3).filterMode = (FilterMode)1;
			try
			{
				Graphics.Blit((Texture)(object)P_0, temporary);
				Graphics.Blit((Texture)(object)temporary, temporary2);
				Graphics.Blit((Texture)(object)temporary2, temporary3);
				if (F1448 >= 1.15f)
				{
					int num11 = Mathf.Max(10, num9 / 2);
					int num12 = Mathf.Max(10, num10 / 2);
					RenderTexture temporary4 = RenderTexture.GetTemporary(num11, num12, 0, (RenderTextureFormat)0);
					((Texture)temporary4).filterMode = (FilterMode)1;
					try
					{
						Graphics.Blit((Texture)(object)temporary3, temporary4);
						Graphics.Blit((Texture)(object)temporary4, temporary3);
					}
					finally
					{
						RenderTexture.ReleaseTemporary(temporary4);
					}
				}
				Graphics.Blit((Texture)(object)temporary3, temporary2);
				Graphics.Blit((Texture)(object)temporary2, temporary);
				Graphics.Blit((Texture)(object)temporary, F1445);
				M1631(F1445);
				F1450 = Time.frameCount;
				F1451 = Time.realtimeSinceStartup;
				F1449 = F1448;
				F1452 = ((Texture)P_0).width;
				F1453 = ((Texture)P_0).height;
			}
			finally
			{
				RenderTexture.ReleaseTemporary(temporary3);
				RenderTexture.ReleaseTemporary(temporary2);
				RenderTexture.ReleaseTemporary(temporary);
			}
		}
		catch
		{
		}
		finally
		{
			Graphics.Blit((Texture)(object)P_0, P_1);
		}
	}

	private void M1631(RenderTexture P_0)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		if ((Object)(object)F1447 == (Object)null)
		{
			Shader val = Shader.Find("Hidden/Internal-Colored");
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			F1447 = new Material(val)
			{
				hideFlags = (HideFlags)61
			};
			F1447.SetInt("_SrcBlend", 1);
			F1447.SetInt("_DstBlend", 0);
			F1447.SetInt("_Cull", 0);
			F1447.SetInt("_ZWrite", 0);
			F1447.SetInt("_ZTest", 8);
			F1447.SetInt("_ColorMask", 1);
		}
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = P_0;
		GL.PushMatrix();
		GL.LoadOrtho();
		try
		{
			F1447.SetPass(0);
			GL.Begin(7);
			GL.Color(new Color(0f, 0f, 0f, 1f));
			GL.Vertex3(0f, 0f, 0f);
			GL.Vertex3(1f, 0f, 0f);
			GL.Vertex3(1f, 1f, 0f);
			GL.Vertex3(0f, 1f, 0f);
			GL.End();
		}
		finally
		{
			GL.PopMatrix();
			RenderTexture.active = active;
		}
	}

	private void M1632()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F1446 != (Object)null)
		{
			return;
		}
		F1446 = new Texture2D(96, 96, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[9216];
		for (int i = 0; i < 96; i++)
		{
			float num = (float)i / 95f * 2f - 1f;
			for (int j = 0; j < 96; j++)
			{
				float num2 = (float)j / 95f * 2f - 1f;
				float num3 = num2 * num2 * 0.72f + num * num * 0.88f;
				float num4 = Mathf.Clamp01(1f - num3 * 0.65f);
				byte b = (byte)Mathf.RoundToInt(Mathf.Lerp(8f, 28f, num4));
				byte b2 = (byte)Mathf.RoundToInt(Mathf.Lerp(6f, 18f, num4));
				byte b3 = (byte)Mathf.RoundToInt(Mathf.Lerp(15f, 48f, num4));
				array[i * 96 + j] = new Color32(b, b2, b3, (byte)246);
			}
		}
		F1446.SetPixels32(array);
		F1446.Apply();
	}

	public void M1633(float P_0, float P_1, float P_2, float P_3 = 0.44f)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type != 7 || P_2 <= 0.005f)
		{
			return;
		}
		Color color = GUI.color;
		try
		{
			Rect val = new Rect(0f, 0f, P_0, P_1);
			if (HasLiveBlur)
			{
				float num = Mathf.Clamp01(P_2 * Mathf.Lerp(0.55f, 0.96f, Mathf.InverseLerp(0.2f, 1.4f, F1448)));
				GUI.color = new Color(1f, 1f, 1f, num);
				GUI.DrawTexture(val, (Texture)(object)F1445, (ScaleMode)0, true);
			}
			else
			{
				M1632();
				GUI.color = new Color(1f, 1f, 1f, P_2 * 0.84f);
				GUI.DrawTexture(val, (Texture)(object)F1446, (ScaleMode)0, true);
			}
			GUI.color = Color.white;
			Color val2 = Color.Lerp(new Color(0.025f, 0.018f, 0.048f, P_3 * P_2), new Color(UiTheme.F0324.r * 0.14f, UiTheme.F0324.g * 0.1f, UiTheme.F0324.b * 0.22f, P_3 * P_2), 0.35f);
			GraphicsDraw.FillRect(0f, 0f, P_0, P_1, val2);
		}
		finally
		{
			GUI.color = color;
		}
	}

	public void M1634(Rect P_0, float P_1)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type != 7 || P_1 <= 0.005f)
		{
			return;
		}
		Rect val = new Rect(Mathf.Round(P_0.x + 4f), Mathf.Round(P_0.y + 4f), Mathf.Max(8f, Mathf.Round(P_0.width - 8f)), Mathf.Max(8f, Mathf.Round(P_0.height - 8f)));
		Color color = GUI.color;
		GUI.BeginClip(val);
		try
		{
			Rect val2 = new Rect(0f - val.x, 0f - val.y, (float)Screen.width, (float)Screen.height);
			if (HasLiveBlur)
			{
				float num = Mathf.Clamp01(P_1 * Mathf.Lerp(0.62f, 0.96f, Mathf.InverseLerp(0.2f, 1.4f, F1448)));
				GUI.color = new Color(1f, 1f, 1f, num);
				GUI.DrawTexture(val2, (Texture)(object)F1445, (ScaleMode)0, true);
			}
			else
			{
				M1632();
				GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(P_1 * 0.72f));
				GUI.DrawTexture(new Rect(0f, 0f, val.width, val.height), (Texture)(object)F1446, (ScaleMode)0, true);
			}
		}
		finally
		{
			GUI.EndClip();
			GUI.color = color;
		}
	}

	private void M1635()
	{
		if ((Object)(object)F1444 != (Object)null)
		{
			F1444.F1454 = null;
			Object.Destroy((Object)(object)F1444);
			F1444 = null;
		}
		F1443 = null;
	}

	public void M1636()
	{
		M1635();
		if ((Object)(object)F1445 != (Object)null)
		{
			F1445.Release();
			Object.Destroy((Object)(object)F1445);
			F1445 = null;
		}
		if ((Object)(object)F1446 != (Object)null)
		{
			Object.Destroy((Object)(object)F1446);
			F1446 = null;
		}
		if ((Object)(object)F1447 != (Object)null)
		{
			Object.Destroy((Object)(object)F1447);
			F1447 = null;
		}
	}
}
