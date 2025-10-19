using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using EFT.Console.Core;
using EFT.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D5D RID: 7517
	public class ConsoleScreen : UIInputNode
	{
		// Token: 0x0600E605 RID: 58885 RVA: 0x00210FFA File Offset: 0x0020F1FA
		public void method_0()
		{
			ConsoleScreen.Processor.RegisterCommandGroup<GClass2474>();
			ConsoleScreen.Processor.RegisterCommand<GClass2476>();
		}

		// Token: 0x0600E606 RID: 58886 RVA: 0x005AB23C File Offset: 0x005A943C
		public static void ApplyStartCommands()
		{
			string @string = PlayerPrefs.GetString("ConsoleStartCommands");
			if (@string != null)
			{
				foreach (string input in @string.Split('\n', StringSplitOptions.None))
				{
					MonoBehaviourSingleton<PreloaderUI>.Instance.Console.TryCommand(input);
				}
			}
		}

		// Token: 0x0600E607 RID: 58887 RVA: 0x00211012 File Offset: 0x0020F212
		public static void SwitchDebugLogEnabled()
		{
			GClass817.DebugLogsEnabled(!GClass817.IsDebugLogEnabled());
		}

		// Token: 0x0600E608 RID: 58888 RVA: 0x00211021 File Offset: 0x0020F221
		public static void SwitchStackTraceEnabled()
		{
			GClass817.StackTraceEnabled(!GClass817.IsStackTraceEnabled());
		}

		// Token: 0x170027BF RID: 10175
		// (get) Token: 0x0600E609 RID: 58889 RVA: 0x00211030 File Offset: 0x0020F230
		// (set) Token: 0x0600E60A RID: 58890 RVA: 0x00211038 File Offset: 0x0020F238
		public bool IsConsoleVisible { get; set; }

		// Token: 0x170027C0 RID: 10176
		// (get) Token: 0x0600E60B RID: 58891 RVA: 0x00211041 File Offset: 0x0020F241
		// (set) Token: 0x0600E60C RID: 58892 RVA: 0x00211048 File Offset: 0x0020F248
		public static bool WarningVisibility { get; set; } = true;

		// Token: 0x170027C1 RID: 10177
		// (get) Token: 0x0600E60D RID: 58893 RVA: 0x00211050 File Offset: 0x0020F250
		// (set) Token: 0x0600E60E RID: 58894 RVA: 0x00211057 File Offset: 0x0020F257
		public static bool ErrorsVisibility { get; set; } = true;

		// Token: 0x170027C2 RID: 10178
		// (get) Token: 0x0600E60F RID: 58895 RVA: 0x0021105F File Offset: 0x0020F25F
		// (set) Token: 0x0600E610 RID: 58896 RVA: 0x00211066 File Offset: 0x0020F266
		public static bool LogsVisibility { get; set; } = true;

		// Token: 0x170027C3 RID: 10179
		// (get) Token: 0x0600E611 RID: 58897 RVA: 0x0021106E File Offset: 0x0020F26E
		// (set) Token: 0x0600E612 RID: 58898 RVA: 0x00211075 File Offset: 0x0020F275
		public static bool IAmDevShowMeLogs { get; set; } = false;

		// Token: 0x170027C4 RID: 10180
		// (get) Token: 0x0600E613 RID: 58899 RVA: 0x0021107D File Offset: 0x0020F27D
		// (set) Token: 0x0600E614 RID: 58900 RVA: 0x00211085 File Offset: 0x0020F285
		public int Int32_0
		{
			get
			{
				return this.int_3;
			}
			set
			{
				this.int_3 = value;
				this._consoleSlider.value = (float)this.int_3;
			}
		}

		// Token: 0x0600E615 RID: 58901 RVA: 0x002110A0 File Offset: 0x0020F2A0
		public void Awake()
		{
		}

		// Token: 0x0600E616 RID: 58902 RVA: 0x005AB284 File Offset: 0x005A9484
		public void Update()
		{
			if (!this.IsConsoleVisible || this.int_2 <= 0)
			{
				return;
			}
			DateTime now = EFTDateTimeClass.Now;
			if ((now - this.dateTime_0).TotalMilliseconds <= 100.0)
			{
				return;
			}
			this.method_7();
			this.dateTime_0 = now;
		}

		// Token: 0x0600E617 RID: 58903 RVA: 0x002110A2 File Offset: 0x0020F2A2
		public void OnDisable()
		{
			this._consoleSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.method_6));
			this._consoleAutoCompletePanel.OnSelect -= this.method_13;
			this.coroutine_0 = null;
		}

		// Token: 0x0600E618 RID: 58904 RVA: 0x002110DE File Offset: 0x0020F2DE
		public void OnDestroy()
		{
			Application.logMessageReceived -= this.method_3;
			this.bool_7 = false;
		}

		// Token: 0x0600E619 RID: 58905 RVA: 0x002110F8 File Offset: 0x0020F2F8
		public void OnProfileReceive(Profile profile)
		{
			this.ememberCategory_0 = profile.Info.MemberCategory;
			if (this.ememberCategory_0.Is(EMemberCategory.Developer))
			{
				this.method_2();
			}
		}

		// Token: 0x0600E61A RID: 58906 RVA: 0x005AB2D8 File Offset: 0x005A94D8
		public void InitConsole()
		{
			base.gameObject.SetActive(true);
			this.method_1(false);
			if (this.bool_7)
			{
				return;
			}
			this.bool_7 = true;
			if (this._timePanel != null)
			{
				this._timePanel.text = "";
			}
			if (this._logsPanel != null)
			{
				this._logsPanel.text = "";
			}
			this.dictionary_0 = new Dictionary<string, string>
			{
				{
					"[OK]",
					"green"
				},
				{
					"[ERROR]",
					"red"
				}
			};
			Application.logMessageReceived += this.method_3;
			this._enterCommandField.onEndEdit.AddListener(new UnityAction<string>(this.method_16));
			this.method_0();
		}

		// Token: 0x0600E61B RID: 58907 RVA: 0x0021111F File Offset: 0x0020F31F
		public static void Log(string statement)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.Console.method_4(statement, string.Empty, LogType.Log);
		}

		// Token: 0x0600E61C RID: 58908 RVA: 0x00211137 File Offset: 0x0020F337
		public static void LogWarning(string statement)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.Console.method_4(statement, string.Empty, LogType.Warning);
		}

		// Token: 0x0600E61D RID: 58909 RVA: 0x0021114F File Offset: 0x0020F34F
		public static void LogFormat(string statement, params object[] args)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.Console.method_4(string.Format(statement, args), string.Empty, LogType.Log);
		}

		// Token: 0x0600E61E RID: 58910 RVA: 0x0021116D File Offset: 0x0020F36D
		public static void LogError(string statement)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.Console.method_4(statement, string.Empty, LogType.Error);
		}

		// Token: 0x0600E61F RID: 58911 RVA: 0x00211185 File Offset: 0x0020F385
		public static void LogException(Exception exception)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.Console.method_4(exception.Message, exception.StackTrace, LogType.Error);
		}

		// Token: 0x0600E620 RID: 58912 RVA: 0x005AB3A4 File Offset: 0x005A95A4
		public void method_1(bool isActive)
		{
			this.IsConsoleVisible = isActive;
			int childCount = base.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				GameObject gameObject = base.transform.GetChild(i).gameObject;
				if (gameObject != base.gameObject && gameObject != this._consoleAutoCompletePanel.gameObject)
				{
					gameObject.SetActive(isActive);
				}
			}
		}

		// Token: 0x0600E621 RID: 58913 RVA: 0x002111A3 File Offset: 0x0020F3A3
		public void OnEnable()
		{
			this._consoleSlider.onValueChanged.AddListener(new UnityAction<float>(this.method_6));
			this._consoleAutoCompletePanel.OnSelect += this.method_13;
		}

		// Token: 0x0600E622 RID: 58914 RVA: 0x005AB40C File Offset: 0x005A960C
		public void Show()
		{
			if (this == null)
			{
				return;
			}
			if (base.gameObject == null)
			{
				return;
			}
			if (this.IsConsoleVisible)
			{
				return;
			}
			if (this.coroutine_0 != null)
			{
				return;
			}
			UIEventSystem.Instance.SetTemporaryStatus(true);
			base.gameObject.SetActive(true);
			this.method_1(true);
			base.transform.SetAsLastSibling();
			this._logsPanel.Show(new Action<PointerEventData>(this.method_14));
			if (this._enterCommandField.isFocused)
			{
				return;
			}
			this.coroutine_0 = this.WaitOneFrame(new Action(this.method_17));
			this.OnEnable();
		}

		// Token: 0x0600E623 RID: 58915 RVA: 0x005AB4B0 File Offset: 0x005A96B0
		public void method_2()
		{
			ConsoleScreen.Processor.RegisterCommand<bool>("silentmode", new Action<bool>(this.method_18), "Toggle console output");
			ConsoleScreen.Processor.RegisterCommand("stfu", new Action(this.method_19), "Disables all the console output");
		}

		// Token: 0x0600E624 RID: 58916 RVA: 0x005AB500 File Offset: 0x005A9700
		public void method_3(string condition, string stacktrace, LogType type)
		{
			if (!ConsoleScreen.IAmDevShowMeLogs)
			{
				return;
			}
			if (type != LogType.Log)
			{
				if (type != LogType.Warning)
				{
					switch (type)
					{
					case LogType.Error:
						if (!ConsoleScreen.ErrorsVisibility)
						{
							return;
						}
						break;
					case LogType.Assert:
						if (!ConsoleScreen.ErrorsVisibility)
						{
							return;
						}
						break;
					case LogType.Warning:
						if (!ConsoleScreen.WarningVisibility)
						{
							return;
						}
						break;
					case LogType.Log:
						if (!ConsoleScreen.LogsVisibility)
						{
							return;
						}
						break;
					case LogType.Exception:
						if (!ConsoleScreen.ErrorsVisibility)
						{
							return;
						}
						break;
					}
					this.method_4(condition, stacktrace, type);
					return;
				}
			}
		}

		// Token: 0x0600E625 RID: 58917 RVA: 0x005AB574 File Offset: 0x005A9774
		public void method_4(string condition, string stacktrace, LogType type)
		{
			string text = null;
			if (condition.Length > 250)
			{
				condition = condition.Substring(0, 250) + "...";
			}
			foreach (KeyValuePair<string, string> keyValuePair in this.dictionary_0)
			{
				string text2;
				string text3;
				keyValuePair.Deconstruct(out text2, out text3);
				string text4 = text2;
				string color = text3;
				int num = condition.IndexOf(text4, StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					condition = condition.Remove(num, text4.Length);
					text = ConsoleScreen.smethod_0(color);
					break;
				}
			}
			string text5 = string.Format("[{0}] : {1}", type, condition);
			if (stacktrace != null && (type == LogType.Exception || type == LogType.Error || type == LogType.Assert))
			{
				text5 = stacktrace.Split('\n', StringSplitOptions.None).Aggregate(text5, new Func<string, string, string>(ConsoleScreen.Class2743.class2743_0.method_0));
			}
			bool flag = false;
			if (text == null)
			{
				switch (type)
				{
				case LogType.Error:
				case LogType.Assert:
				case LogType.Exception:
					text = ConsoleScreen.smethod_0("red");
					if (ConsoleScreen.ErrorsVisibility && !this.bool_6)
					{
						flag = true;
						goto IL_142;
					}
					goto IL_142;
				case LogType.Warning:
					text = ConsoleScreen.smethod_0("yellow");
					goto IL_142;
				}
				text = ConsoleScreen.smethod_0("white");
			}
			IL_142:
			foreach (string log in text5.Split('\n', StringSplitOptions.None))
			{
				this.method_5(log, text);
			}
			if (flag)
			{
				this.PullUpConsole();
			}
		}

		// Token: 0x0600E626 RID: 58918 RVA: 0x002111D8 File Offset: 0x0020F3D8
		public void PullUpConsole()
		{
			if (this.ememberCategory_0.Is(EMemberCategory.Developer))
			{
				this.Show();
			}
		}

		// Token: 0x0600E627 RID: 58919 RVA: 0x005AB70C File Offset: 0x005A990C
		public static string smethod_0(string color)
		{
			return string.Concat(new string[]
			{
				"<color=",
				color,
				">",
				EFTDateTimeClass.Now.ToString("[HH:mm:ss]"),
				": </color>"
			});
		}

		// Token: 0x0600E628 RID: 58920 RVA: 0x005AB758 File Offset: 0x005A9958
		public void method_5(string log, string timeStamp)
		{
			if (this == null || base.gameObject == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(log))
			{
				return;
			}
			this.int_1 = (this.int_1 + 1) % 2000;
			this.string_0[this.int_1] = log;
			this.string_1[this.int_1] = timeStamp;
			if (this.int_0 < 2000)
			{
				this.int_0++;
			}
			this.int_2++;
		}

		// Token: 0x0600E629 RID: 58921 RVA: 0x002111EE File Offset: 0x0020F3EE
		public void method_6(float value)
		{
			this.Int32_0 = (int)value;
			this.method_7();
		}

		// Token: 0x0600E62A RID: 58922 RVA: 0x005AB7E0 File Offset: 0x005A99E0
		public void method_7()
		{
			if (this.int_0 == 0)
			{
				return;
			}
			this.int_2 = 0;
			this.int_3 = Mathf.Clamp(this.Int32_0, 0, Mathf.Max(0, this.int_0));
			if (this._timePanel != null && this._logsPanel != null)
			{
				int num = Mathf.Min(60, this.int_0);
				ConsoleScreen.stringBuilder_0.Clear();
				for (int i = 0; i < num; i++)
				{
					int num2 = (this.int_1 - this.int_3 - i + 2000) % 2000;
					if (i > 0)
					{
						ConsoleScreen.stringBuilder_0.Append('\n');
					}
					ConsoleScreen.stringBuilder_0.Append(this.string_1[num2]);
				}
				this._timePanel.SetText(ConsoleScreen.stringBuilder_0.ToString(), true);
				ConsoleScreen.stringBuilder_0.Clear();
				for (int j = 0; j < num; j++)
				{
					int num3 = (this.int_1 - this.int_3 - j + 2000) % 2000;
					if (j > 0)
					{
						ConsoleScreen.stringBuilder_0.Append('\n');
					}
					ConsoleScreen.stringBuilder_0.Append(this.string_0[num3]);
				}
				this._logsPanel.text = ConsoleScreen.stringBuilder_0.ToString();
			}
			this._consoleSlider.maxValue = (float)this.int_0;
		}

		// Token: 0x0600E62B RID: 58923 RVA: 0x005AB938 File Offset: 0x005A9B38
		public void TryCommand(IConsoleCommand input)
		{
			string input2 = ConsoleScreen.Processor.PrintCommand(input);
			this.TryCommand(input2);
		}

		// Token: 0x0600E62C RID: 58924 RVA: 0x005AB958 File Offset: 0x005A9B58
		public void TryCommand(string input)
		{
			input = input.Trim();
			if (string.IsNullOrEmpty(input))
			{
				return;
			}
			bool flag = false;
			if (input.StartsWith("!"))
			{
				flag = true;
				input = input.Remove(0, 1);
			}
			foreach (ValueTuple<IConsoleCommand, ConstructorFindResult> valueTuple in ConsoleScreen.Processor.Parse(input))
			{
				IConsoleCommand item = valueTuple.Item1;
				ConstructorFindResult item2 = valueTuple.Item2;
				if (item2.Exception != null && !ConsoleScreen.smethod_1(input))
				{
					if (item2.Exception is CommandSearchException)
					{
						this.method_4(item2.Exception.Message, null, LogType.Error);
					}
					else
					{
						Debug.LogException(item2.Exception);
					}
				}
				else if (item2.Exception == null && item != null)
				{
					if (flag)
					{
						ConsoleScreen.Processor.ExecuteImmediately(new IConsoleCommand[]
						{
							item
						});
					}
					else
					{
						ConsoleScreen.Processor.Execute(item, null);
					}
				}
			}
			if (this.list_1.Count == 0 || !this.list_1[this.list_1.Count - 1].Equals(input, StringComparison.OrdinalIgnoreCase))
			{
				this.list_1.Add(input);
			}
			this._enterCommandField.text = "";
			this._enterCommandField.ActivateInputField();
			this._enterCommandField.Select();
			this.method_12();
		}

		// Token: 0x0600E62D RID: 58925 RVA: 0x002111FE File Offset: 0x0020F3FE
		public override void Close()
		{
			this.WaitForEndOfFrame(new Action(this.method_15));
		}

		// Token: 0x0600E62E RID: 58926 RVA: 0x005ABAA4 File Offset: 0x005A9CA4
		public void Clear()
		{
			this.int_0 = 0;
			this.int_1 = -1;
			this.int_2 = 0;
			if (this._logsPanel != null)
			{
				this._logsPanel.text = "";
			}
			if (this._timePanel != null)
			{
				this._timePanel.text = "";
			}
			this._consoleSlider.maxValue = 0f;
			this.Int32_0 = 0;
		}

		// Token: 0x0600E62F RID: 58927 RVA: 0x00211213 File Offset: 0x0020F413
		public static bool smethod_1(string input)
		{
			return input == "`" || input == "ё" || input == "Ё";
		}

		// Token: 0x0600E630 RID: 58928 RVA: 0x005ABB1C File Offset: 0x005A9D1C
		public void method_8()
		{
			if (this.list_1.Count <= 0)
			{
				return;
			}
			this.int_7 = Mathf.Clamp(this.int_7, 1, this.list_1.Count);
			this._enterCommandField.text = (this.string_2 = this.list_1[this.list_1.Count - this.int_7]);
			this._enterCommandField.caretPosition = this._enterCommandField.text.Length;
		}

		// Token: 0x0600E631 RID: 58929 RVA: 0x0021123C File Offset: 0x0020F43C
		public void LateUpdate()
		{
			if (!this.IsConsoleVisible)
			{
				return;
			}
			this.method_10();
			this.method_9();
		}

		// Token: 0x0600E632 RID: 58930 RVA: 0x005ABBA4 File Offset: 0x005A9DA4
		public void method_9()
		{
			if (this.bool_5)
			{
				return;
			}
			if (this.list_1.Count <= 0)
			{
				return;
			}
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				this.int_7++;
				this.method_8();
				return;
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				this.int_7--;
				this.method_8();
			}
		}

		// Token: 0x0600E633 RID: 58931 RVA: 0x005ABC0C File Offset: 0x005A9E0C
		public void method_10()
		{
			string text = this._enterCommandField.text;
			if (text.Length <= 0)
			{
				this.method_12();
				return;
			}
			if (this.string_2 == text)
			{
				return;
			}
			this.method_11(text);
		}

		// Token: 0x0600E634 RID: 58932 RVA: 0x005ABC4C File Offset: 0x005A9E4C
		public void method_11(string input)
		{
			this.string_2 = input;
			AutoCompleteItem[] array = ConsoleScreen.Processor.CalculateAutoCompleteVariants(this.string_2, 15);
			this.bool_5 = (array.Length != 0);
			if (this.bool_5)
			{
				this._consoleAutoCompletePanel.UpdateList(array);
			}
			this._consoleAutoCompletePanel.gameObject.SetActive(this.bool_5);
		}

		// Token: 0x0600E635 RID: 58933 RVA: 0x00211253 File Offset: 0x0020F453
		public void method_12()
		{
			if (!this.bool_5)
			{
				return;
			}
			this.bool_5 = false;
			this._consoleAutoCompletePanel.gameObject.SetActive(this.bool_5);
			this.string_2 = this._enterCommandField.text;
		}

		// Token: 0x0600E636 RID: 58934 RVA: 0x005ABCA8 File Offset: 0x005A9EA8
		public void method_13(AutoCompleteItem item)
		{
			if (!this.bool_5)
			{
				return;
			}
			this._enterCommandField.text = item.Result;
			if (!this._enterCommandField.text.EndsWith(ConsoleSerializer.COMMAND_NAME_SEPARATOR.ToString()))
			{
				this.method_12();
			}
			int num = this._enterCommandField.text.IndexOf(" ", this._enterCommandField.caretPosition, StringComparison.Ordinal);
			this._enterCommandField.caretPosition = ((num > -1) ? (num + 1) : this._enterCommandField.text.Length);
			this._enterCommandField.ActivateInputField();
			this._enterCommandField.Select();
		}

		// Token: 0x0600E637 RID: 58935 RVA: 0x005ABD50 File Offset: 0x005A9F50
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape) && this.IsConsoleVisible)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.method_15();
				return InputNode.ETranslateResult.BlockAll;
			}
			if (command.IsCommand(ECommand.ShowConsole))
			{
				if (this.IsConsoleVisible)
				{
					this.method_15();
					return InputNode.ETranslateResult.BlockAll;
				}
				this.Show();
			}
			if (command.IsCommand(ECommand.MakeScreenshot))
			{
				return InputNode.ETranslateResult.Ignore;
			}
			if (!this.IsConsoleVisible)
			{
				return InputNode.ETranslateResult.Ignore;
			}
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600E638 RID: 58936 RVA: 0x0021128C File Offset: 0x0020F48C
		public override void TranslateAxes(ref float[] axes)
		{
			if (this.IsConsoleVisible)
			{
				axes = null;
			}
		}

		// Token: 0x0600E639 RID: 58937 RVA: 0x00211299 File Offset: 0x0020F499
		public override ECursorResult ShouldLockCursor()
		{
			if (!this.IsConsoleVisible)
			{
				return ECursorResult.Ignore;
			}
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600E63A RID: 58938 RVA: 0x002112A6 File Offset: 0x0020F4A6
		public void method_14(PointerEventData eventData)
		{
			this.Int32_0 += ((eventData.scrollDelta.y > 0f) ? -2 : 2);
			this._consoleSlider.value = (float)this.Int32_0;
			this.method_7();
		}

		// Token: 0x0600E63B RID: 58939 RVA: 0x002112E4 File Offset: 0x0020F4E4
		public void method_15()
		{
			this.method_12();
			this.method_1(false);
			UIEventSystem.Instance.SetTemporaryStatus(false);
			this.OnDisable();
		}

		// Token: 0x0600E63E RID: 58942 RVA: 0x00211371 File Offset: 0x0020F571
		[CompilerGenerated]
		public void method_16(string txt)
		{
			if (!this.IsConsoleVisible)
			{
				return;
			}
			this.TryCommand(txt);
		}

		// Token: 0x0600E63F RID: 58943 RVA: 0x005ABDBC File Offset: 0x005A9FBC
		[CompilerGenerated]
		public void method_17()
		{
			if (!(this == null) && base.gameObject.activeSelf)
			{
				if (ConsoleScreen.smethod_1(this._enterCommandField.text))
				{
					this._enterCommandField.text = "";
				}
				this._enterCommandField.ActivateInputField();
				this._enterCommandField.Select();
				this.coroutine_0 = null;
				return;
			}
			this.coroutine_0 = null;
		}

		// Token: 0x0600E640 RID: 58944 RVA: 0x00211383 File Offset: 0x0020F583
		[CompilerGenerated]
		public void method_18(bool isEnabled)
		{
			this.bool_6 = isEnabled;
		}

		// Token: 0x0600E641 RID: 58945 RVA: 0x0021138C File Offset: 0x0020F58C
		[CompilerGenerated]
		public void method_19()
		{
			this.bool_6 = true;
		}

		// Token: 0x0400AE2C RID: 44588
		public const string CONSOLE_START_COMMANDS_SAVE_KEY = "ConsoleStartCommands";

		// Token: 0x0400AE2D RID: 44589
		[SerializeField]
		private Slider _consoleSlider;

		// Token: 0x0400AE2E RID: 44590
		[SerializeField]
		private TMP_InputField _enterCommandField;

		// Token: 0x0400AE2F RID: 44591
		[SerializeField]
		private TextMeshProUGUI _timePanel;

		// Token: 0x0400AE30 RID: 44592
		[SerializeField]
		private TMP_InputFieldNoScroll _logsPanel;

		// Token: 0x0400AE31 RID: 44593
		[SerializeField]
		private ConsoleAutoCompletePanel _consoleAutoCompletePanel;

		// Token: 0x0400AE32 RID: 44594
		private static readonly StringBuilder stringBuilder_0 = new StringBuilder(2048);

		// Token: 0x0400AE33 RID: 44595
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400AE34 RID: 44596
		public static readonly ConsoleProcessor Processor = new ConsoleProcessor();

		// Token: 0x0400AE35 RID: 44597
		[CompilerGenerated]
		private static bool bool_1;

		// Token: 0x0400AE36 RID: 44598
		[CompilerGenerated]
		private static bool bool_2;

		// Token: 0x0400AE37 RID: 44599
		[CompilerGenerated]
		private static bool bool_3;

		// Token: 0x0400AE38 RID: 44600
		[CompilerGenerated]
		private static bool bool_4;

		// Token: 0x0400AE39 RID: 44601
		private readonly string[] string_0 = new string[2000];

		// Token: 0x0400AE3A RID: 44602
		private readonly string[] string_1 = new string[2000];

		// Token: 0x0400AE3B RID: 44603
		private int int_0;

		// Token: 0x0400AE3C RID: 44604
		private int int_1 = -1;

		// Token: 0x0400AE3D RID: 44605
		private int int_2;

		// Token: 0x0400AE3E RID: 44606
		private DateTime dateTime_0;

		// Token: 0x0400AE3F RID: 44607
		private Dictionary<string, string> dictionary_0;

		// Token: 0x0400AE40 RID: 44608
		private int int_3;

		// Token: 0x0400AE41 RID: 44609
		private string string_2;

		// Token: 0x0400AE42 RID: 44610
		private bool bool_5;

		// Token: 0x0400AE43 RID: 44611
		private const int int_4 = 100;

		// Token: 0x0400AE44 RID: 44612
		private const int int_5 = 60;

		// Token: 0x0400AE45 RID: 44613
		private const int int_6 = 2000;

		// Token: 0x0400AE46 RID: 44614
		private int int_7;

		// Token: 0x0400AE47 RID: 44615
		private EMemberCategory ememberCategory_0;

		// Token: 0x0400AE48 RID: 44616
		private readonly List<string> list_1 = new List<string>();

		// Token: 0x0400AE49 RID: 44617
		private Coroutine coroutine_0;

		// Token: 0x0400AE4A RID: 44618
		private bool bool_6;

		// Token: 0x0400AE4B RID: 44619
		private bool bool_7;

		// Token: 0x020033B0 RID: 13232
		[CompilerGenerated]
		[Serializable]
		public class Class2743
		{
			// Token: 0x0601491E RID: 84254 RVA: 0x00257552 File Offset: 0x00255752
			public string method_0(string current, string item)
			{
				return item + "\n" + current;
			}

			// Token: 0x040113B5 RID: 70581
			public static readonly ConsoleScreen.Class2743 class2743_0 = new ConsoleScreen.Class2743();

			// Token: 0x040113B6 RID: 70582
			public static Func<string, string, string> func_0;
		}
	}
}
