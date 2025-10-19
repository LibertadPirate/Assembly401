using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.InputSystem
{
	// Token: 0x02001387 RID: 4999
	[Serializable]
	public class InputSource
	{
		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x06009FDB RID: 40923 RVA: 0x001E2504 File Offset: 0x001E0704
		[JsonIgnore]
		public bool IsEmpty
		{
			get
			{
				return this.keyCode.Count == 0 && string.IsNullOrEmpty(this.axisName);
			}
		}

		// Token: 0x06009FDC RID: 40924 RVA: 0x004E06B0 File Offset: 0x004DE8B0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.axisName))
			{
				stringBuilder.Append("\"");
				stringBuilder.Append(this.axisName);
				stringBuilder.Append(this.positiveAxis ? "+" : "-");
				stringBuilder.Append("\"");
			}
			for (int i = 0; i < this.keyCode.Count; i++)
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(" + ");
				}
				stringBuilder.Append("\"");
				stringBuilder.Append(GClass2376.GetKeyNameAlias(this.keyCode[i]));
				stringBuilder.Append("\"");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06009FDD RID: 40925 RVA: 0x004E0770 File Offset: 0x004DE970
		public InputSource Clone()
		{
			return new InputSource
			{
				isAxis = this.isAxis,
				keyCode = new List<KeyCode>(this.keyCode),
				axisName = this.axisName,
				positiveAxis = this.positiveAxis,
				deadZone = this.deadZone,
				sensitivity = this.sensitivity
			};
		}

		// Token: 0x06009FDE RID: 40926 RVA: 0x004E07D0 File Offset: 0x004DE9D0
		public void AddKey(KeyCode key)
		{
			for (int i = 0; i < this.keyCode.Count; i++)
			{
				if (key <= this.keyCode[i])
				{
					this.keyCode.Insert(i, key);
					return;
				}
			}
			this.keyCode.Add(key);
		}

		// Token: 0x06009FDF RID: 40927 RVA: 0x004E081C File Offset: 0x004DEA1C
		public bool Check(EGameKey gameKey)
		{
			List<KeyCode> list;
			if (InputSource.ForbiddenForAxisWithDefaultKey.TryGetValue(gameKey, out list) && (this.isAxis || !string.IsNullOrEmpty(this.axisName)))
			{
				this.isAxis = false;
				this.axisName = null;
				this.keyCode = list;
				return true;
			}
			return false;
		}

		// Token: 0x06009FE0 RID: 40928 RVA: 0x001E2520 File Offset: 0x001E0720
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06009FE1 RID: 40929 RVA: 0x004E0868 File Offset: 0x004DEA68
		public override bool Equals(object obj)
		{
			InputSource inputSource = obj as InputSource;
			if (inputSource == null)
			{
				return false;
			}
			if (this.isAxis == inputSource.isAxis && ((string.IsNullOrEmpty(this.axisName) && string.IsNullOrEmpty(inputSource.axisName)) || string.Equals(this.axisName, inputSource.axisName)) && this.positiveAxis == inputSource.positiveAxis && Math.Abs(this.deadZone - inputSource.deadZone) <= 1E-45f)
			{
				if (this.keyCode.Count == inputSource.keyCode.Count)
				{
					for (int i = 0; i < this.keyCode.Count; i++)
					{
						if (this.keyCode[i] != inputSource.keyCode[i])
						{
							return false;
						}
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06009FE2 RID: 40930 RVA: 0x004E093C File Offset: 0x004DEB3C
		public static EKeyPress Listen(ref InputSource inputSource, EGameKey gameKey)
		{
			foreach (KeyCode keyCode in InputSource.ValidKeyCodes)
			{
				if (Input.GetKey(keyCode))
				{
					if (!inputSource.keyCode.Contains(keyCode))
					{
						inputSource.isAxis = false;
						inputSource.AddKey(keyCode);
						return EKeyPress.Down;
					}
				}
				else if (inputSource.keyCode.Contains(keyCode))
				{
					return EKeyPress.Up;
				}
			}
			if (InputSource.ForbiddenForAxisWithDefaultKey.ContainsKey(gameKey))
			{
				return EKeyPress.None;
			}
			foreach (string text in InputSource.ValidAxes)
			{
				float axisRaw = Input.GetAxisRaw(text);
				if (axisRaw >= 0.5f || axisRaw <= -0.5f)
				{
					inputSource.isAxis = true;
					inputSource.axisName = text;
					inputSource.positiveAxis = (axisRaw > 0f);
					return EKeyPress.Up;
				}
			}
			return EKeyPress.None;
		}

		// Token: 0x06009FE4 RID: 40932 RVA: 0x004E0A0C File Offset: 0x004DEC0C
		// Note: this type is marked as 'beforefieldinit'.
		static InputSource()
		{
			IEnumerable<KeyCode> values = GClass866<KeyCode>.Values;
			KeyCode[] array = new KeyCode[3];
			RuntimeHelpers.InitializeArray(array, fieldof(Class3645.Struct1315_5).FieldHandle);
			InputSource.ValidKeyCodes = values.Except(array).ToArray<KeyCode>();
			InputSource.ValidAxes = new string[]
			{
				"Mouse Scroll"
			};
			InputSource.ForbiddenForAxisWithDefaultKey = new Dictionary<EGameKey, List<KeyCode>>
			{
				{
					EGameKey.Shoot,
					new List<KeyCode>
					{
						KeyCode.Mouse0
					}
				}
			};
		}

		// Token: 0x040082B3 RID: 33459
		[NonSerialized]
		public static KeyCode[] ValidKeyCodes;

		// Token: 0x040082B4 RID: 33460
		[NonSerialized]
		public static string[] ValidAxes;

		// Token: 0x040082B5 RID: 33461
		[NonSerialized]
		public static Dictionary<EGameKey, List<KeyCode>> ForbiddenForAxisWithDefaultKey;

		// Token: 0x040082B6 RID: 33462
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public bool isAxis;

		// Token: 0x040082B7 RID: 33463
		public List<KeyCode> keyCode = new List<KeyCode>();

		// Token: 0x040082B8 RID: 33464
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string axisName;

		// Token: 0x040082B9 RID: 33465
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public bool positiveAxis;

		// Token: 0x040082BA RID: 33466
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public float deadZone;

		// Token: 0x040082BB RID: 33467
		[DefaultValue(1f)]
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public float sensitivity = 1f;
	}
}
