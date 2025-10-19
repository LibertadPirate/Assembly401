using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000D6 RID: 214
public class GraphManager : MonoBehaviour
{
	// Token: 0x06000597 RID: 1431 RVA: 0x001792E1 File Offset: 0x001774E1
	public static bool smethod_0()
	{
		return false;
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x0027E150 File Offset: 0x0027C350
	public static void DrawRectangle(Vector4 rect, bool isWorldSpace, Matrix4x4 trs, bool invertCoordinate)
	{
		GL.Color(Color.white);
		Vector3 vector = new Vector3(rect.x, rect.y, 0f);
		Vector3 vector2 = new Vector3(rect.x + rect.z, rect.y, 0f);
		Vector3 vector3 = new Vector3(rect.x, rect.y + rect.w, 0f);
		Vector3 vector4 = new Vector3(rect.x + rect.z, rect.y + rect.w, 0f);
		if (isWorldSpace)
		{
			vector = trs.MultiplyPoint(vector);
			vector2 = trs.MultiplyPoint(vector2);
			vector3 = trs.MultiplyPoint(vector3);
			vector4 = trs.MultiplyPoint(vector4);
		}
		if (isWorldSpace)
		{
			invertCoordinate = false;
		}
		GraphManager.DrawLine(vector, vector2, invertCoordinate);
		GraphManager.DrawLine(vector3, vector4, invertCoordinate);
		GraphManager.DrawLine(vector, vector3, invertCoordinate);
		GraphManager.DrawLine(vector2, vector4, invertCoordinate);
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x001792E4 File Offset: 0x001774E4
	public static void DrawLine(Vector3 A, Vector3 B, bool invertCoordinate)
	{
		if (invertCoordinate)
		{
			A.y = 1f - A.y;
			B.y = 1f - B.y;
		}
		GL.Vertex(A);
		GL.Vertex(B);
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x0017931B File Offset: 0x0017751B
	public static void smethod_1(Material material, bool isWorldSpace)
	{
		material.SetPass(0);
		if (!isWorldSpace)
		{
			GL.LoadOrtho();
		}
		GL.Begin(1);
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x00179333 File Offset: 0x00177533
	public static void smethod_2()
	{
		GL.End();
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x0027E234 File Offset: 0x0027C434
	public static GameObject smethod_3()
	{
		if (GraphManager.GraphManagerUI == null)
		{
			GraphManager.GraphManagerUI = GameObject.Find("GraphManager_UI");
			if (GraphManager.GraphManagerUI == null)
			{
				GraphManager.GraphManagerUI = new GameObject();
				GraphManager.GraphManagerUI.transform.position = new Vector3(0f, 0f, 0f);
				GraphManager.GraphManagerUI.name = "GraphManager_UI";
			}
		}
		if (GraphManager.GraphManagerUI && GraphManager.GraphsUI == null)
		{
			GraphManager.GraphsUI = GameObject.Find("Graphs_UI");
			if (GraphManager.GraphsUI == null)
			{
				GraphManager.GraphsUI = new GameObject();
				GraphManager.GraphsUI.transform.parent = GraphManager.GraphManagerUI.transform;
				GraphManager.GraphsUI.name = "Graphs_UI";
			}
		}
		return GraphManager.GraphManagerUI;
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x0027E314 File Offset: 0x0027C514
	public void Start()
	{
		GraphManager.Graph = new GraphManager.GClass12();
		if (!this.material_0)
		{
			this.material_0 = new Material(GClass872.Find("Hidden/GPUGraph"));
			this.material_0.hideFlags = HideFlags.HideAndDontSave;
		}
		GraphManager.smethod_3();
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x0017933A File Offset: 0x0017753A
	public void Update()
	{
		if (GraphManager.Graph != null)
		{
			GraphManager.Graph.Update();
			return;
		}
		GraphManager.Graph = new GraphManager.GClass12();
		GraphManager.smethod_3();
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x0027E360 File Offset: 0x0027C560
	public void method_0()
	{
		if (GraphManager.Graph != null)
		{
			foreach (KeyValuePair<string, GraphManager.GClass11> keyValuePair in GraphManager.Graph.Graphs)
			{
				keyValuePair.Value.Render(this.material_0);
			}
		}
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x0027E3CC File Offset: 0x0027C5CC
	public static void SaveCurrentResults(string filePath)
	{
		if (GraphManager.Graph != null)
		{
			if (File.Exists(filePath))
			{
				File.Delete(filePath);
			}
			StreamWriter streamWriter = new StreamWriter(filePath, true);
			streamWriter.WriteLine("Last movement history (horizontal lines): ");
			int num = 10;
			int num2 = 0;
			string text = "";
			foreach (KeyValuePair<string, GraphManager.GClass11> keyValuePair in GraphManager.Graph.Graphs)
			{
				foreach (GraphManager.GStruct1 gstruct in keyValuePair.Value.DataPairs)
				{
					num2++;
					text = text + gstruct.Value.ToString("0.00") + " | ";
					if (num2 == num)
					{
						streamWriter.WriteLine(text);
						num2 = 0;
						text = "";
					}
				}
				streamWriter.WriteLine(text);
				num2 = 0;
				text = "";
				streamWriter.WriteLine();
				streamWriter.WriteLine();
				streamWriter.WriteLine();
				streamWriter.WriteLine();
				streamWriter.WriteLine();
			}
			streamWriter.Close();
		}
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x0017935E File Offset: 0x0017755E
	public void OnRenderObject()
	{
		this.method_0();
	}

	// Token: 0x0400058A RID: 1418
	public static GraphManager.GClass12 Graph;

	// Token: 0x0400058B RID: 1419
	public static GameObject GraphManagerUI;

	// Token: 0x0400058C RID: 1420
	public static GameObject GraphsUI;

	// Token: 0x0400058D RID: 1421
	private Material material_0;

	// Token: 0x02002203 RID: 8707
	public struct GStruct0
	{
		// Token: 0x06010D08 RID: 68872 RVA: 0x0022EBC6 File Offset: 0x0022CDC6
		public GStruct0(Vector3 translation, Quaternion rotation, Vector3 scale)
		{
			this.Translation = translation;
			this.Rotation = rotation;
			this.Scale = scale;
			this.TRS = Matrix4x4.TRS(translation, rotation, scale);
		}

		// Token: 0x0400CFA3 RID: 53155
		public Vector3 Translation;

		// Token: 0x0400CFA4 RID: 53156
		public Quaternion Rotation;

		// Token: 0x0400CFA5 RID: 53157
		public Vector3 Scale;

		// Token: 0x0400CFA6 RID: 53158
		public Matrix4x4 TRS;
	}

	// Token: 0x02002204 RID: 8708
	public struct GStruct1
	{
		// Token: 0x06010D09 RID: 68873 RVA: 0x0022EBEB File Offset: 0x0022CDEB
		public GStruct1(float value)
		{
			this = default(GraphManager.GStruct1);
			this.Value = value;
			this.Color = Color.red;
		}

		// Token: 0x06010D0A RID: 68874 RVA: 0x0022EC06 File Offset: 0x0022CE06
		public GStruct1(float value, Color color)
		{
			this = default(GraphManager.GStruct1);
			this.Value = value;
			this.Color = color;
		}

		// Token: 0x06010D0B RID: 68875 RVA: 0x0022EC1D File Offset: 0x0022CE1D
		public GStruct1(float value, Color color, bool mark, Color markColor)
		{
			this = default(GraphManager.GStruct1);
			this.Value = value;
			this.Color = color;
			this.Mark = mark;
			this.MarkColor = markColor;
		}

		// Token: 0x17002CA1 RID: 11425
		// (get) Token: 0x06010D0C RID: 68876 RVA: 0x0022EC43 File Offset: 0x0022CE43
		// (set) Token: 0x06010D0D RID: 68877 RVA: 0x0022EC4B File Offset: 0x0022CE4B
		public float Value { readonly get; set; }

		// Token: 0x17002CA2 RID: 11426
		// (get) Token: 0x06010D0E RID: 68878 RVA: 0x0022EC54 File Offset: 0x0022CE54
		// (set) Token: 0x06010D0F RID: 68879 RVA: 0x0022EC5C File Offset: 0x0022CE5C
		public Color Color { readonly get; set; }

		// Token: 0x17002CA3 RID: 11427
		// (get) Token: 0x06010D10 RID: 68880 RVA: 0x0022EC65 File Offset: 0x0022CE65
		// (set) Token: 0x06010D11 RID: 68881 RVA: 0x0022EC6D File Offset: 0x0022CE6D
		public bool Mark { readonly get; set; }

		// Token: 0x17002CA4 RID: 11428
		// (get) Token: 0x06010D12 RID: 68882 RVA: 0x0022EC76 File Offset: 0x0022CE76
		// (set) Token: 0x06010D13 RID: 68883 RVA: 0x0022EC7E File Offset: 0x0022CE7E
		public Color MarkColor { readonly get; set; }

		// Token: 0x0400CFA7 RID: 53159
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400CFA8 RID: 53160
		[CompilerGenerated]
		[NonSerialized]
		public Color Color_0;

		// Token: 0x0400CFA9 RID: 53161
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400CFAA RID: 53162
		[CompilerGenerated]
		[NonSerialized]
		public Color Color_1;
	}

	// Token: 0x02002205 RID: 8709
	public class GClass11
	{
		// Token: 0x17002CA5 RID: 11429
		// (get) Token: 0x06010D14 RID: 68884 RVA: 0x0022EC87 File Offset: 0x0022CE87
		// (set) Token: 0x06010D15 RID: 68885 RVA: 0x0022EC8F File Offset: 0x0022CE8F
		public bool IsWorldSpace { get; set; }

		// Token: 0x17002CA6 RID: 11430
		// (get) Token: 0x06010D16 RID: 68886 RVA: 0x0022EC98 File Offset: 0x0022CE98
		// (set) Token: 0x06010D17 RID: 68887 RVA: 0x0022ECA0 File Offset: 0x0022CEA0
		public GraphManager.GStruct0 TRS { get; set; }

		// Token: 0x17002CA7 RID: 11431
		// (get) Token: 0x06010D18 RID: 68888 RVA: 0x0022ECA9 File Offset: 0x0022CEA9
		// (set) Token: 0x06010D19 RID: 68889 RVA: 0x0022ECB1 File Offset: 0x0022CEB1
		public int MaxNumPoints { get; set; }

		// Token: 0x17002CA8 RID: 11432
		// (get) Token: 0x06010D1A RID: 68890 RVA: 0x0022ECBA File Offset: 0x0022CEBA
		// (set) Token: 0x06010D1B RID: 68891 RVA: 0x0022ECC2 File Offset: 0x0022CEC2
		public float MinValue { get; set; }

		// Token: 0x17002CA9 RID: 11433
		// (get) Token: 0x06010D1C RID: 68892 RVA: 0x0022ECCB File Offset: 0x0022CECB
		// (set) Token: 0x06010D1D RID: 68893 RVA: 0x0022ECD3 File Offset: 0x0022CED3
		public float MaxValue { get; set; }

		// Token: 0x17002CAA RID: 11434
		// (get) Token: 0x06010D1E RID: 68894 RVA: 0x0022ECDC File Offset: 0x0022CEDC
		// (set) Token: 0x06010D1F RID: 68895 RVA: 0x0022ECE4 File Offset: 0x0022CEE4
		public bool AutoMaxValue { get; set; }

		// Token: 0x17002CAB RID: 11435
		// (get) Token: 0x06010D20 RID: 68896 RVA: 0x0022ECED File Offset: 0x0022CEED
		// (set) Token: 0x06010D21 RID: 68897 RVA: 0x0022ECF5 File Offset: 0x0022CEF5
		public bool AutoMinValue { get; set; }

		// Token: 0x17002CAC RID: 11436
		// (get) Token: 0x06010D22 RID: 68898 RVA: 0x0022ECFE File Offset: 0x0022CEFE
		// (set) Token: 0x06010D23 RID: 68899 RVA: 0x0022ED06 File Offset: 0x0022CF06
		public float CurrentValue { get; set; }

		// Token: 0x17002CAD RID: 11437
		// (get) Token: 0x06010D24 RID: 68900 RVA: 0x0022ED0F File Offset: 0x0022CF0F
		// (set) Token: 0x06010D25 RID: 68901 RVA: 0x0022ED17 File Offset: 0x0022CF17
		public float AverageValue { get; set; }

		// Token: 0x17002CAE RID: 11438
		// (get) Token: 0x06010D26 RID: 68902 RVA: 0x0022ED20 File Offset: 0x0022CF20
		// (set) Token: 0x06010D27 RID: 68903 RVA: 0x0022ED28 File Offset: 0x0022CF28
		public float CurrentRange { get; set; }

		// Token: 0x17002CAF RID: 11439
		// (get) Token: 0x06010D28 RID: 68904 RVA: 0x0022ED31 File Offset: 0x0022CF31
		// (set) Token: 0x06010D29 RID: 68905 RVA: 0x0022ED39 File Offset: 0x0022CF39
		public Vector4 Rectangle { get; set; }

		// Token: 0x06010D2A RID: 68906 RVA: 0x006432A4 File Offset: 0x006414A4
		public GClass11()
		{
			this.DataPairs = new List<GraphManager.GStruct1>();
			this.MaxNumPoints = 400;
			this.Int_1 = 0;
			this.Rectangle = new Vector4(0f, 0f, 1f, 0.2f);
			this.Name = "";
			this.ParentUI = null;
			this.MinValue = -1f;
			this.MaxValue = 9f;
			this.ResetDefault();
		}

		// Token: 0x06010D2B RID: 68907 RVA: 0x0022ED42 File Offset: 0x0022CF42
		public void ResetDefault()
		{
			this.CurrentValue = 0f;
			this.AverageValue = 0f;
			this.CurrentRange = this.MaxValue - this.MinValue;
			this.IsWorldSpace = false;
		}

		// Token: 0x06010D2C RID: 68908 RVA: 0x00643324 File Offset: 0x00641524
		public void ResetUI()
		{
			if (this.CanvasUI)
			{
				UnityEngine.Object.Destroy(this.CanvasUI);
				this.CanvasUI = null;
				this.Canvas = null;
				this.CanvasRect = null;
			}
			if (this.MaxUI)
			{
				UnityEngine.Object.Destroy(this.MaxUI);
				this.MaxUI = null;
				this.MaxText = null;
			}
			if (this.MinUI)
			{
				UnityEngine.Object.Destroy(this.MinUI);
				this.MinUI = null;
				this.MinText = null;
			}
			if (this.AvgUI)
			{
				UnityEngine.Object.Destroy(this.AvgUI);
				this.AvgUI = null;
				this.AvgText = null;
			}
		}

		// Token: 0x06010D2D RID: 68909 RVA: 0x006433D0 File Offset: 0x006415D0
		public void UpdateStats(float dataPoint)
		{
			this.ResetDefault();
			if (this.AutoMaxValue)
			{
				this.MaxValue = float.MinValue;
			}
			if (this.AutoMinValue)
			{
				this.MinValue = float.MaxValue;
			}
			for (int i = 0; i < this.DataPairs.Count; i++)
			{
				float value = this.DataPairs[i].Value;
				if (this.AutoMaxValue && this.MaxValue < value)
				{
					this.MaxValue = value;
				}
				if (this.AutoMinValue && this.MinValue > value)
				{
					this.MinValue = value;
				}
			}
			this.AverageValue = this.DataPairs[this.DataPairs.Count - 1].Value;
			this.CurrentValue = dataPoint;
			this.CurrentRange = this.MaxValue - this.MinValue;
		}

		// Token: 0x06010D2E RID: 68910 RVA: 0x006434A4 File Offset: 0x006416A4
		public void InitializeParentUI()
		{
			if (this.ParentUI == null)
			{
				if (GraphManager.GraphManagerUI == null || GraphManager.GraphsUI == null)
				{
					GraphManager.smethod_3();
				}
				if (GraphManager.GraphManagerUI)
				{
					foreach (object obj in GraphManager.GraphManagerUI.transform)
					{
						Transform transform = (Transform)obj;
						if (string.Equals(transform.gameObject.name, "Graphs_UI"))
						{
							this.ParentUI = transform.gameObject;
							break;
						}
					}
				}
			}
		}

		// Token: 0x06010D2F RID: 68911 RVA: 0x00643560 File Offset: 0x00641760
		public void UpdateUI()
		{
			this.InitializeParentUI();
			if (this.ParentUI)
			{
				if (this.CanvasUI == null)
				{
					string name = string.Format("{0}_Canvas_{1}", this.IsWorldSpace ? "WS" : "SS", this.Name);
					this.CanvasUI = GameObject.Find(name);
					if (this.CanvasUI == null)
					{
						this.CanvasUI = new GameObject();
						this.CanvasUI.transform.parent = this.ParentUI.transform;
						this.CanvasUI.gameObject.name = name;
						this.Canvas = this.CanvasUI.AddComponent<Canvas>();
						if (this.IsWorldSpace)
						{
							this.Canvas.renderMode = RenderMode.WorldSpace;
						}
						else if (GraphManager.smethod_0())
						{
							this.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
							this.Canvas.worldCamera = Camera.current;
							this.Canvas.planeDistance = 126f;
						}
						else
						{
							this.Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
						}
						this.CanvasRect = this.Canvas.GetComponent<RectTransform>();
						this.CanvasRect.anchorMin = new Vector2(0f, 0f);
						this.CanvasRect.anchorMax = new Vector2(0f, 0f);
						this.CanvasUI.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 5000f;
						this.CanvasUI.AddComponent<GraphicRaycaster>();
					}
					else
					{
						this.Canvas = this.CanvasUI.GetComponent<Canvas>();
						this.CanvasRect = this.Canvas.GetComponent<RectTransform>();
					}
				}
				if (this.CanvasRect)
				{
					this.CanvasRect.position = this.TRS.Translation;
					this.CanvasRect.rotation = this.TRS.Rotation;
					this.CanvasRect.sizeDelta = new Vector2(this.TRS.Scale.x, this.TRS.Scale.y);
				}
				Vector2 zero = Vector2.zero;
				if (this.IsWorldSpace)
				{
					zero = new Vector2(0.8f, 0.2f);
				}
				else
				{
					zero = new Vector2(100f, 20f);
				}
				if (this.CanvasUI != null)
				{
					if (this.MaxUI == null)
					{
						string name2 = string.Format("{0}_{1}", this.CanvasUI.gameObject.name, "Max");
						this.MaxUI = GameObject.Find(name2);
						if (this.MaxUI == null)
						{
							this.MaxUI = new GameObject();
							this.MaxUI.transform.parent = this.CanvasUI.transform;
							this.MaxUI.gameObject.name = name2;
							this.MaxText = this.MaxUI.AddComponent<Text>();
							this.MaxText.text = "20.0";
							this.MaxText.color = Color.white;
							this.MaxText.font = (Font)Resources.GetBuiltinResource(typeof(Font), "Arial.ttf");
							this.MaxText.alignment = TextAnchor.UpperLeft;
						}
						else
						{
							this.MaxText = this.MaxUI.GetComponent<Text>();
						}
						this.MaxTransform = this.MaxText.GetComponent<RectTransform>();
						this.MaxTransform.sizeDelta = zero;
						this.MaxTransform.localScale = new Vector3(1f, 1f, 1f);
					}
					if (this.MaxTransform)
					{
						if (this.IsWorldSpace)
						{
							this.MaxTransform.localPosition = new Vector3(0f - this.TRS.Scale.x / 2f + this.MaxTransform.sizeDelta.x / 2f, 0f + this.TRS.Scale.y / 2f - this.MaxTransform.sizeDelta.y / 2f, 0f);
						}
						else
						{
							this.MaxTransform.localPosition = new Vector3(0f - (float)Screen.width / 2f + this.MaxTransform.sizeDelta.x / 2f + this.Rectangle.x * (float)Screen.width, (float)Screen.height / 2f - this.MaxTransform.sizeDelta.y / 2f - this.Rectangle.y * (float)Screen.height, 0f);
						}
					}
					if (this.AvgUI == null)
					{
						string name3 = string.Format("{0}_{1}", this.CanvasUI.gameObject.name, "Avg");
						this.AvgUI = GameObject.Find(name3);
						if (this.AvgUI == null)
						{
							this.AvgUI = new GameObject();
							this.AvgUI.transform.parent = this.CanvasUI.transform;
							this.AvgUI.gameObject.name = string.Format("{0}_{1}", this.CanvasUI.gameObject.name, "Avg");
							this.AvgText = this.AvgUI.AddComponent<Text>();
							this.AvgText.text = "0.0f";
							this.AvgText.color = Color.white;
							this.AvgText.font = (Font)Resources.GetBuiltinResource(typeof(Font), "Arial.ttf");
							this.AvgText.alignment = TextAnchor.MiddleLeft;
						}
						else
						{
							this.AvgText = this.AvgUI.GetComponent<Text>();
						}
						this.AvgTransform = this.AvgText.GetComponent<RectTransform>();
						this.AvgTransform.sizeDelta = zero;
						this.AvgTransform.localScale = new Vector3(1f, 1f, 1f);
					}
					if (this.AvgTransform)
					{
						if (this.IsWorldSpace)
						{
							this.AvgTransform.localPosition = new Vector3(0f - this.TRS.Scale.x / 2f + this.AvgTransform.sizeDelta.x / 2f, 0f, 0f);
						}
						else
						{
							this.AvgTransform.localPosition = new Vector3(0f - (float)Screen.width / 2f + this.AvgTransform.sizeDelta.x / 2f + this.Rectangle.x * (float)Screen.width, (float)Screen.height / 2f - this.Rectangle.y * (float)Screen.height - 0.5f * this.Rectangle.w * (float)Screen.height, 0f);
						}
					}
					if (this.MinUI == null)
					{
						string name4 = string.Format("{0}_{1}", this.CanvasUI.gameObject.name, "Min");
						this.MinUI = GameObject.Find(name4);
						if (this.MinUI == null)
						{
							this.MinUI = new GameObject();
							this.MinUI.transform.parent = this.CanvasUI.transform;
							this.MinUI.gameObject.name = string.Format("{0}_{1}", this.CanvasUI.gameObject.name, "Min");
							this.MinText = this.MinUI.AddComponent<Text>();
							this.MinText.text = "20.0";
							this.MinText.color = Color.white;
							this.MinText.font = (Font)Resources.GetBuiltinResource(typeof(Font), "Arial.ttf");
							this.MinText.alignment = TextAnchor.LowerLeft;
						}
						else
						{
							this.MinText = this.MinUI.GetComponent<Text>();
						}
						this.MinTransform = this.MinText.GetComponent<RectTransform>();
						this.MinTransform.sizeDelta = zero;
						this.MinTransform.localScale = new Vector3(1f, 1f, 1f);
					}
					if (this.MinTransform)
					{
						if (this.IsWorldSpace)
						{
							this.MinTransform.localPosition = new Vector3(0f - this.TRS.Scale.x / 2f + this.MinTransform.sizeDelta.x / 2f, 0f - this.TRS.Scale.y / 2f + this.MinTransform.sizeDelta.y / 2f, 0f);
							return;
						}
						this.MinTransform.localPosition = new Vector3(0f - (float)Screen.width / 2f + this.MinTransform.sizeDelta.x / 2f + this.Rectangle.x * (float)Screen.width, (float)Screen.height / 2f + this.MinTransform.sizeDelta.y / 2f - this.Rectangle.y * (float)Screen.height - 1f * this.Rectangle.w * (float)Screen.height, 0f);
					}
				}
			}
		}

		// Token: 0x06010D30 RID: 68912 RVA: 0x00643ED4 File Offset: 0x006420D4
		public void AddPair(float dataPoint)
		{
			this.DataPairs.Add(new GraphManager.GStruct1(dataPoint));
			this.TRS = default(GraphManager.GStruct0);
			this.Shrink();
			this.UpdateStats(dataPoint);
			this.UpdateUI();
		}

		// Token: 0x06010D31 RID: 68913 RVA: 0x00643F14 File Offset: 0x00642114
		public void AddPair(float dataPoint, Color color)
		{
			this.DataPairs.Add(new GraphManager.GStruct1(dataPoint, color));
			this.TRS = default(GraphManager.GStruct0);
			this.Shrink();
			this.UpdateStats(dataPoint);
		}

		// Token: 0x06010D32 RID: 68914 RVA: 0x0022ED74 File Offset: 0x0022CF74
		public void AddPair(float dataPoint, Color color, Rect rectangle)
		{
			this.method_0(new GraphManager.GStruct1(dataPoint, color), rectangle);
		}

		// Token: 0x06010D33 RID: 68915 RVA: 0x0022ED84 File Offset: 0x0022CF84
		public void AddPair(float dataPoint, Color color, bool mark, Color markColor, Rect rectangle)
		{
			this.method_0(new GraphManager.GStruct1(dataPoint, color, mark, markColor), rectangle);
		}

		// Token: 0x06010D34 RID: 68916 RVA: 0x00643F50 File Offset: 0x00642150
		public void method_0(GraphManager.GStruct1 dataPair, Rect rectangle)
		{
			this.Rectangle = new Vector4(rectangle.x / (float)Screen.width, rectangle.y / (float)Screen.height, rectangle.width / (float)Screen.width, rectangle.height / (float)Screen.height);
			this.DataPairs.Add(dataPair);
			this.TRS = default(GraphManager.GStruct0);
			this.Shrink();
			this.UpdateStats(dataPair.Value);
			this.UpdateUI();
		}

		// Token: 0x06010D35 RID: 68917 RVA: 0x0022ED98 File Offset: 0x0022CF98
		public void AddPair(float dataPoint, GraphManager.GStruct0 trs)
		{
			this.AddPair(dataPoint);
			this.IsWorldSpace = true;
			this.TRS = trs;
			this.Rectangle = new Vector4(0f, 0f, 1f, 1f);
			this.UpdateUI();
		}

		// Token: 0x06010D36 RID: 68918 RVA: 0x0022EDD4 File Offset: 0x0022CFD4
		public void AddPair(float dataPoint, Color color, GraphManager.GStruct0 trs)
		{
			this.AddPair(dataPoint, color);
			this.IsWorldSpace = true;
			this.TRS = trs;
			this.Rectangle = new Vector4(0f, 0f, 1f, 1f);
			this.UpdateUI();
		}

		// Token: 0x06010D37 RID: 68919 RVA: 0x0022EE11 File Offset: 0x0022D011
		public void Shrink()
		{
			if (this.DataPairs.Count > this.MaxNumPoints)
			{
				this.DataPairs.RemoveAt(0);
			}
		}

		// Token: 0x06010D38 RID: 68920 RVA: 0x0022EE32 File Offset: 0x0022D032
		public void Reset()
		{
			this.DataPairs.RemoveRange(0, this.DataPairs.Count - 1);
			this.ResetDefault();
			this.ResetUI();
		}

		// Token: 0x06010D39 RID: 68921 RVA: 0x00643FD4 File Offset: 0x006421D4
		public void Update()
		{
			if (this.Int_1 != this.MaxNumPoints)
			{
				this.Int_1 = this.MaxNumPoints;
				if (this.DataPairs.Count > 0)
				{
					this.Reset();
				}
			}
			if (this.DataPairs.Count > 0)
			{
				this.CurrentValue = this.DataPairs[this.DataPairs.Count - 1].Value;
			}
		}

		// Token: 0x06010D3A RID: 68922 RVA: 0x00644044 File Offset: 0x00642244
		public float GetX(int index, float offset)
		{
			float num = (float)index;
			float num2 = (float)this.MaxNumPoints - 1f;
			return num / num2 + offset;
		}

		// Token: 0x06010D3B RID: 68923 RVA: 0x00644068 File Offset: 0x00642268
		public float GetY(int index)
		{
			return (this.DataPairs[index].Value - this.MinValue) / this.CurrentRange;
		}

		// Token: 0x06010D3C RID: 68924 RVA: 0x00644098 File Offset: 0x00642298
		public void Render(Material graphMaterial)
		{
			if (this.CurrentRange != 0f && (float)this.DataPairs.Count > 1f)
			{
				GraphManager.smethod_1(graphMaterial, this.IsWorldSpace);
				float offset = (this.DataPairs.Count != this.MaxNumPoints) ? (1f - (float)this.DataPairs.Count / (float)this.MaxNumPoints) : 0f;
				for (int i = 1; i < this.DataPairs.Count; i++)
				{
					Vector3 vector = new Vector3(this.GetX(i - 1, offset), this.GetY(i - 1), 0f);
					Vector3 vector2 = new Vector3(this.GetX(i, offset), this.GetY(i), 0f);
					vector = this.method_1(vector);
					vector2 = this.method_1(vector2);
					if (this.DataPairs[i].Mark)
					{
						GL.Color(this.DataPairs[i].MarkColor);
						Vector3 a = this.method_1(new Vector3(this.GetX(i, offset), -0.1f, 0f));
						Vector3 b = vector2;
						GraphManager.DrawLine(a, b, false);
					}
					GL.Color(this.DataPairs[i].Color);
					GraphManager.DrawLine(vector, vector2, false);
				}
				if (this.IsWorldSpace)
				{
					Vector4 rectangle = this.Rectangle;
					rectangle.x -= 0.5f;
					rectangle.y -= 0.5f;
					GraphManager.DrawRectangle(rectangle, this.IsWorldSpace, this.TRS.TRS, true);
				}
				else
				{
					GraphManager.DrawRectangle(this.Rectangle, this.IsWorldSpace, this.TRS.TRS, true);
				}
				GraphManager.smethod_2();
				this.UpdateText();
				return;
			}
		}

		// Token: 0x06010D3D RID: 68925 RVA: 0x00644264 File Offset: 0x00642464
		public Vector3 method_1(Vector3 pos)
		{
			if (this.IsWorldSpace)
			{
				pos.x -= 0.5f;
				pos.y -= 0.5f;
				pos = this.TRS.TRS.MultiplyPoint(pos);
			}
			else
			{
				pos = Vector3.Min(Vector3.one, pos);
				pos.x *= this.Rectangle.z;
				pos.y *= this.Rectangle.w;
				pos.x += this.Rectangle.x;
				pos.y = 1f - this.Rectangle.y - this.Rectangle.w + pos.y;
			}
			return pos;
		}

		// Token: 0x06010D3E RID: 68926 RVA: 0x00644330 File Offset: 0x00642530
		public void UpdateText()
		{
			if (this.MaxText)
			{
				this.MaxText.text = this.MaxValue.ToString("0.00");
			}
			if (this.MinText)
			{
				this.MinText.text = this.MinValue.ToString("0.00");
			}
			if (this.AvgText)
			{
				this.AvgText.text = this.AverageValue.ToString("0.00");
			}
		}

		// Token: 0x0400CFAB RID: 53163
		public GameObject ParentUI;

		// Token: 0x0400CFAC RID: 53164
		public List<GraphManager.GStruct1> DataPairs;

		// Token: 0x0400CFAD RID: 53165
		public string Name;

		// Token: 0x0400CFAE RID: 53166
		public GameObject CanvasUI;

		// Token: 0x0400CFAF RID: 53167
		public Canvas Canvas;

		// Token: 0x0400CFB0 RID: 53168
		public RectTransform CanvasRect;

		// Token: 0x0400CFB1 RID: 53169
		public GameObject MaxUI;

		// Token: 0x0400CFB2 RID: 53170
		public GameObject MinUI;

		// Token: 0x0400CFB3 RID: 53171
		public GameObject AvgUI;

		// Token: 0x0400CFB4 RID: 53172
		public Text MaxText;

		// Token: 0x0400CFB5 RID: 53173
		public Text MinText;

		// Token: 0x0400CFB6 RID: 53174
		public Text AvgText;

		// Token: 0x0400CFB7 RID: 53175
		public RectTransform MaxTransform;

		// Token: 0x0400CFB8 RID: 53176
		public RectTransform AvgTransform;

		// Token: 0x0400CFB9 RID: 53177
		public RectTransform MinTransform;

		// Token: 0x0400CFBA RID: 53178
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400CFBB RID: 53179
		[CompilerGenerated]
		[NonSerialized]
		public GraphManager.GStruct0 Gstruct0_0;

		// Token: 0x0400CFBC RID: 53180
		[CompilerGenerated]
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400CFBD RID: 53181
		[NonSerialized]
		public int Int_1;

		// Token: 0x0400CFBE RID: 53182
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400CFBF RID: 53183
		[CompilerGenerated]
		[NonSerialized]
		public float Float_1;

		// Token: 0x0400CFC0 RID: 53184
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x0400CFC1 RID: 53185
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_2;

		// Token: 0x0400CFC2 RID: 53186
		[CompilerGenerated]
		[NonSerialized]
		public float Float_2;

		// Token: 0x0400CFC3 RID: 53187
		[CompilerGenerated]
		[NonSerialized]
		public float Float_3;

		// Token: 0x0400CFC4 RID: 53188
		[CompilerGenerated]
		[NonSerialized]
		public float Float_4;

		// Token: 0x0400CFC5 RID: 53189
		[CompilerGenerated]
		[NonSerialized]
		public Vector4 Vector4_0;
	}

	// Token: 0x02002206 RID: 8710
	public class GClass12
	{
		// Token: 0x06010D3F RID: 68927 RVA: 0x0022EE59 File Offset: 0x0022D059
		public GClass12()
		{
			this.Graphs = new Dictionary<string, GraphManager.GClass11>();
		}

		// Token: 0x06010D40 RID: 68928 RVA: 0x006443C0 File Offset: 0x006425C0
		public void Update()
		{
			foreach (KeyValuePair<string, GraphManager.GClass11> keyValuePair in this.Graphs)
			{
				keyValuePair.Value.Update();
			}
		}

		// Token: 0x06010D41 RID: 68929 RVA: 0x0064441C File Offset: 0x0064261C
		public GraphManager.GClass11 Retrieve(string key, float value)
		{
			GraphManager.GClass11 gclass;
			if (!this.Graphs.TryGetValue(key, out gclass))
			{
				gclass = new GraphManager.GClass11();
				gclass.Name = key;
				this.Graphs.Add(key, gclass);
			}
			return gclass;
		}

		// Token: 0x06010D42 RID: 68930 RVA: 0x00644454 File Offset: 0x00642654
		public void ResetAll()
		{
			foreach (KeyValuePair<string, GraphManager.GClass11> keyValuePair in this.Graphs)
			{
				keyValuePair.Value.Reset();
			}
			this.Graphs.Clear();
		}

		// Token: 0x06010D43 RID: 68931 RVA: 0x006444B8 File Offset: 0x006426B8
		public bool Reset(string key)
		{
			GraphManager.GClass11 gclass;
			bool flag = this.Graphs.TryGetValue(key, out gclass);
			if (flag)
			{
				gclass.Reset();
				this.Graphs.Remove(key);
			}
			return flag;
		}

		// Token: 0x06010D44 RID: 68932 RVA: 0x0022EE6C File Offset: 0x0022D06C
		public void Plot(string key, float value)
		{
			this.Retrieve(key, value).AddPair(value);
		}

		// Token: 0x06010D45 RID: 68933 RVA: 0x0022EE7C File Offset: 0x0022D07C
		public void Plot(string key, float value, GraphManager.GStruct0 trs)
		{
			this.Retrieve(key, value).AddPair(value, trs);
		}

		// Token: 0x06010D46 RID: 68934 RVA: 0x0022EE8D File Offset: 0x0022D08D
		public void Plot(string key, float value, Color color)
		{
			this.Retrieve(key, value).AddPair(value, color);
		}

		// Token: 0x06010D47 RID: 68935 RVA: 0x0022EE9E File Offset: 0x0022D09E
		public void Plot(string key, float value, Color color, Rect rectangle)
		{
			this.Retrieve(key, value).AddPair(value, color, rectangle);
		}

		// Token: 0x06010D48 RID: 68936 RVA: 0x0022EEB1 File Offset: 0x0022D0B1
		public void Plot(string key, float value, Color color, bool mark, Color markColor, Rect rectangle)
		{
			this.Retrieve(key, value).AddPair(value, color, mark, markColor, rectangle);
		}

		// Token: 0x06010D49 RID: 68937 RVA: 0x0022EEC8 File Offset: 0x0022D0C8
		public void Plot(string key, float value, Color color, GraphManager.GStruct0 trs)
		{
			this.Retrieve(key, value).AddPair(value, color, trs);
		}

		// Token: 0x0400CFC6 RID: 53190
		public Dictionary<string, GraphManager.GClass11> Graphs;
	}
}
