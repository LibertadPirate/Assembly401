using System;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EFT.BackEnd;
using UnityEngine.Networking;

// Token: 0x02001D49 RID: 7497
public class Class2723
{
	// Token: 0x170027A8 RID: 10152
	// (get) Token: 0x0600E593 RID: 58771 RVA: 0x00210B68 File Offset: 0x0020ED68
	public static string String_0
	{
		get
		{
			return "https://prod.escapefromtarkov.com/getme";
		}
	}

	// Token: 0x170027A9 RID: 10153
	// (get) Token: 0x0600E594 RID: 58772 RVA: 0x00210B6F File Offset: 0x0020ED6F
	public static string String_1
	{
		get
		{
			return "http://prod.escapefromtarkov.com/getme";
		}
	}

	// Token: 0x170027AA RID: 10154
	// (get) Token: 0x0600E595 RID: 58773 RVA: 0x00210B76 File Offset: 0x0020ED76
	public static string String_2
	{
		get
		{
			return "prod.escapefromtarkov.com";
		}
	}

	// Token: 0x170027AB RID: 10155
	// (get) Token: 0x0600E596 RID: 58774 RVA: 0x00210B7D File Offset: 0x0020ED7D
	public static string String_3
	{
		get
		{
			return "8.8.8.8";
		}
	}

	// Token: 0x170027AC RID: 10156
	// (get) Token: 0x0600E597 RID: 58775 RVA: 0x00210B84 File Offset: 0x0020ED84
	public static string String_4
	{
		get
		{
			return "nslookup";
		}
	}

	// Token: 0x170027AD RID: 10157
	// (get) Token: 0x0600E598 RID: 58776 RVA: 0x00210B8B File Offset: 0x0020ED8B
	public static string String_5
	{
		get
		{
			return "tracert";
		}
	}

	// Token: 0x0600E599 RID: 58777 RVA: 0x00210B92 File Offset: 0x0020ED92
	public static Class2723 smethod_0()
	{
		return new Class2723(new Class2723.Class409());
	}

	// Token: 0x0600E59A RID: 58778 RVA: 0x00210B9E File Offset: 0x0020ED9E
	public Class2723(Class2723.Class409 logger)
	{
		this.Class409_0 = logger;
	}

	// Token: 0x0600E59B RID: 58779 RVA: 0x005A994C File Offset: 0x005A7B4C
	public Task<Struct987[]> method_0(CancellationToken token)
	{
		Class2723.Struct984 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Struct987[]>.Create();
		@struct.class2723_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class2723.Struct984>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600E59C RID: 58780 RVA: 0x005A9998 File Offset: 0x005A7B98
	public Task<Struct987[]> method_1(CancellationToken token)
	{
		Class2723.Struct985 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Struct987[]>.Create();
		@struct.class2723_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class2723.Struct985>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600E59D RID: 58781 RVA: 0x005A99E4 File Offset: 0x005A7BE4
	public Task method_2()
	{
		Class2723.Struct986 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class2723_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class2723.Struct986>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400ADBA RID: 44474
	[NonSerialized]
	public Class2723.Class409 Class409_0;

	// Token: 0x0400ADBB RID: 44475
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x0400ADBC RID: 44476
	[NonSerialized]
	public TaskCompletionSource<Struct987[]> TaskCompletionSource_0;

	// Token: 0x0200339A RID: 13210
	public abstract class Class2724
	{
		// Token: 0x17003371 RID: 13169
		// (get) Token: 0x060148BF RID: 84159 RVA: 0x002570C3 File Offset: 0x002552C3
		// (set) Token: 0x060148C0 RID: 84160 RVA: 0x002570CB File Offset: 0x002552CB
		public EDiagnosisSource EDiagnosisSource_0 { get; set; }

		// Token: 0x17003372 RID: 13170
		// (get) Token: 0x060148C1 RID: 84161 RVA: 0x002570D4 File Offset: 0x002552D4
		// (set) Token: 0x060148C2 RID: 84162 RVA: 0x002570DC File Offset: 0x002552DC
		public Class2723 Class2723_0 { get; set; }

		// Token: 0x17003373 RID: 13171
		// (get) Token: 0x060148C3 RID: 84163 RVA: 0x002570E5 File Offset: 0x002552E5
		public LoggerClass LoggerClass
		{
			get
			{
				return this.Class2723_0.Class409_0;
			}
		}

		// Token: 0x060148C4 RID: 84164 RVA: 0x006F19E4 File Offset: 0x006EFBE4
		public Task<Struct987> method_0(Class2723 context, CancellationToken token)
		{
			Class2723.Class2724.Struct977 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Struct987>.Create();
			@struct.class2724_0 = this;
			@struct.context = context;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class2723.Class2724.Struct977>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060148C5 RID: 84165
		public abstract Task<Struct987> vmethod_0(CancellationToken token);

		// Token: 0x060148C6 RID: 84166 RVA: 0x002570F2 File Offset: 0x002552F2
		public Class2724()
		{
		}

		// Token: 0x04011366 RID: 70502
		[CompilerGenerated]
		[NonSerialized]
		public EDiagnosisSource EdiagnosisSource_0;

		// Token: 0x04011367 RID: 70503
		[CompilerGenerated]
		[NonSerialized]
		public Class2723 Class2723_0_1;
	}

	// Token: 0x0200339B RID: 13211
	public class Class409 : LoggerClass
	{
		// Token: 0x060148C7 RID: 84167 RVA: 0x002570FA File Offset: 0x002552FA
		public Class409() : base("ConnectionDiagnostics", LoggerMode.Add, false)
		{
		}

		// Token: 0x060148C8 RID: 84168 RVA: 0x006F1A38 File Offset: 0x006EFC38
		public void method_3(Struct987[] results, TimeSpan timeSpan, bool isCancellationRequested)
		{
			foreach (Struct987 @struct in results)
			{
				string format = string.Format("Source:{0} Succeed:{1} Description:{2}", @struct.EDiagnosisSource_0, @struct.Boolean_0, @struct.String_0);
				if (@struct.Boolean_0 || isCancellationRequested)
				{
					base.LogInfo(format, Array.Empty<object>());
				}
				else
				{
					base.LogError(format, Array.Empty<object>());
				}
			}
			base.LogInfo(string.Format("Connection diagnostics complete. Results count:{0} time:{1} seconds. Cancellation requested:{2}", results.Length, timeSpan.TotalSeconds, isCancellationRequested), Array.Empty<object>());
		}

		// Token: 0x04011368 RID: 70504
		[NonSerialized]
		public const string String_0 = "ConnectionDiagnostics";
	}

	// Token: 0x0200339C RID: 13212
	public class Class2725 : Class2723.Class2724
	{
		// Token: 0x17003374 RID: 13172
		// (get) Token: 0x060148C9 RID: 84169 RVA: 0x00257109 File Offset: 0x00255309
		public static Class2723.Class2725 Class2725_0
		{
			get
			{
				return new Class2723.Class2725
				{
					EDiagnosisSource_0 = EDiagnosisSource.SystemPingProd,
					String_0 = Class2723.String_2
				};
			}
		}

		// Token: 0x17003375 RID: 13173
		// (get) Token: 0x060148CA RID: 84170 RVA: 0x00257122 File Offset: 0x00255322
		public static Class2723.Class2725 Class2725_1
		{
			get
			{
				return new Class2723.Class2725
				{
					EDiagnosisSource_0 = EDiagnosisSource.SystemPing8888,
					String_0 = Class2723.String_3
				};
			}
		}

		// Token: 0x17003376 RID: 13174
		// (get) Token: 0x060148CB RID: 84171 RVA: 0x0025713B File Offset: 0x0025533B
		// (set) Token: 0x060148CC RID: 84172 RVA: 0x00257143 File Offset: 0x00255343
		public string String_0 { get; set; }

		// Token: 0x17003377 RID: 13175
		// (get) Token: 0x060148CD RID: 84173 RVA: 0x0025714C File Offset: 0x0025534C
		public static int Int32_0
		{
			get
			{
				return 1000;
			}
		}

		// Token: 0x060148CE RID: 84174 RVA: 0x006F1ADC File Offset: 0x006EFCDC
		public override Task<Struct987> vmethod_0(CancellationToken token)
		{
			Class2723.Class2725.Struct978 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Struct987>.Create();
			@struct.class2725_0 = this;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class2723.Class2725.Struct978>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x04011369 RID: 70505
		[CompilerGenerated]
		[NonSerialized]
		public string String_0_1;

		// Token: 0x02003AB8 RID: 15032
		[CompilerGenerated]
		public class Class2730
		{
			// Token: 0x060161AD RID: 90541 RVA: 0x00739414 File Offset: 0x00737614
			public void method_0()
			{
				try
				{
					this.ping.SendAsyncCancel();
				}
				catch (Exception)
				{
				}
			}

			// Token: 0x060161AE RID: 90542 RVA: 0x00269B18 File Offset: 0x00267D18
			public Task<PingReply> method_1()
			{
				return this.ping.SendPingAsync(this.class2725_0.String_0, Class2723.Class2725.Int32_0);
			}

			// Token: 0x04012C10 RID: 76816
			public Class2723.Class2725 class2725_0;

			// Token: 0x04012C11 RID: 76817
			public Ping ping;
		}
	}

	// Token: 0x0200339D RID: 13213
	public class Class2726 : Class2723.Class2724
	{
		// Token: 0x17003378 RID: 13176
		// (get) Token: 0x060148D0 RID: 84176 RVA: 0x0025715B File Offset: 0x0025535B
		public static Class2723.Class2726 Class2726_0
		{
			get
			{
				return new Class2723.Class2726
				{
					EDiagnosisSource_0 = EDiagnosisSource.ProcessNSLookup,
					String_0 = Class2723.String_4,
					String_1 = Class2723.String_2
				};
			}
		}

		// Token: 0x17003379 RID: 13177
		// (get) Token: 0x060148D1 RID: 84177 RVA: 0x0025717F File Offset: 0x0025537F
		public static Class2723.Class2726 Class2726_1
		{
			get
			{
				return new Class2723.Class2726
				{
					EDiagnosisSource_0 = EDiagnosisSource.ProcessTracert,
					String_0 = Class2723.String_5,
					String_1 = Class2723.String_2
				};
			}
		}

		// Token: 0x1700337A RID: 13178
		// (get) Token: 0x060148D2 RID: 84178 RVA: 0x002571A4 File Offset: 0x002553A4
		// (set) Token: 0x060148D3 RID: 84179 RVA: 0x002571AC File Offset: 0x002553AC
		public string String_0 { get; set; }

		// Token: 0x1700337B RID: 13179
		// (get) Token: 0x060148D4 RID: 84180 RVA: 0x002571B5 File Offset: 0x002553B5
		// (set) Token: 0x060148D5 RID: 84181 RVA: 0x002571BD File Offset: 0x002553BD
		public string String_1 { get; set; }

		// Token: 0x060148D6 RID: 84182 RVA: 0x006F1B28 File Offset: 0x006EFD28
		public override Task<Struct987> vmethod_0(CancellationToken token)
		{
			Class2723.Class2726.Struct979 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Struct987>.Create();
			@struct.class2726_0 = this;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class2723.Class2726.Struct979>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060148D7 RID: 84183 RVA: 0x006F1B74 File Offset: 0x006EFD74
		public Task<Struct987> method_1(Process process)
		{
			Class2723.Class2726.Struct980 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Struct987>.Create();
			@struct.class2726_0 = this;
			@struct.process = process;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class2723.Class2726.Struct980>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0401136A RID: 70506
		[CompilerGenerated]
		[NonSerialized]
		public string String_0_1;

		// Token: 0x0401136B RID: 70507
		[CompilerGenerated]
		[NonSerialized]
		public string String_1_1;

		// Token: 0x02003ABA RID: 15034
		[CompilerGenerated]
		public class Class2731
		{
			// Token: 0x060161B2 RID: 90546 RVA: 0x00739704 File Offset: 0x00737904
			public void method_0()
			{
				try
				{
					this.process.Kill();
				}
				catch (Exception)
				{
				}
			}

			// Token: 0x04012C1A RID: 76826
			public Process process;
		}

		// Token: 0x02003ABB RID: 15035
		[CompilerGenerated]
		public class Class2732
		{
			// Token: 0x060161B4 RID: 90548 RVA: 0x00269B53 File Offset: 0x00267D53
			public void method_0(object sender, DataReceivedEventArgs e)
			{
				if (e.Data != null)
				{
					this.stringBuilder.AppendLine(e.Data);
				}
			}

			// Token: 0x060161B5 RID: 90549 RVA: 0x00269B6F File Offset: 0x00267D6F
			public void method_1(object sender, DataReceivedEventArgs e)
			{
				if (e.Data != null)
				{
					this.stringBuilder.AppendLine(e.Data);
				}
			}

			// Token: 0x060161B6 RID: 90550 RVA: 0x00739734 File Offset: 0x00737934
			public void method_2(object sender, EventArgs e)
			{
				this.stringBuilder.AppendLine(string.Format("process.ExitCode:{0}", this.process.ExitCode));
				this.succeed = (this.process.ExitCode == 0);
				this.completionSource.SetResult(this.succeed);
			}

			// Token: 0x04012C1B RID: 76827
			public StringBuilder stringBuilder;

			// Token: 0x04012C1C RID: 76828
			public Process process;

			// Token: 0x04012C1D RID: 76829
			public bool succeed;

			// Token: 0x04012C1E RID: 76830
			public TaskCompletionSource<bool> completionSource;
		}
	}

	// Token: 0x0200339E RID: 13214
	public class Class2727 : Class2723.Class2724
	{
		// Token: 0x1700337C RID: 13180
		// (get) Token: 0x060148D9 RID: 84185 RVA: 0x002571CE File Offset: 0x002553CE
		public static Class2723.Class2727 Class2727_0
		{
			get
			{
				return new Class2723.Class2727
				{
					EDiagnosisSource_0 = EDiagnosisSource.UnityPingProd,
					String_0 = Class2723.String_2,
					Boolean_0 = true
				};
			}
		}

		// Token: 0x1700337D RID: 13181
		// (get) Token: 0x060148DA RID: 84186 RVA: 0x002571EE File Offset: 0x002553EE
		public static Class2723.Class2727 Class2727_1
		{
			get
			{
				return new Class2723.Class2727
				{
					EDiagnosisSource_0 = EDiagnosisSource.UnityPing8888,
					String_0 = Class2723.String_3
				};
			}
		}

		// Token: 0x1700337E RID: 13182
		// (get) Token: 0x060148DB RID: 84187 RVA: 0x00257207 File Offset: 0x00255407
		// (set) Token: 0x060148DC RID: 84188 RVA: 0x0025720F File Offset: 0x0025540F
		public string String_0 { get; set; }

		// Token: 0x1700337F RID: 13183
		// (get) Token: 0x060148DD RID: 84189 RVA: 0x00257218 File Offset: 0x00255418
		// (set) Token: 0x060148DE RID: 84190 RVA: 0x00257220 File Offset: 0x00255420
		public bool Boolean_0 { get; set; }

		// Token: 0x17003380 RID: 13184
		// (get) Token: 0x060148DF RID: 84191 RVA: 0x00257229 File Offset: 0x00255429
		public static TimeSpan TimeSpan_0
		{
			get
			{
				return TimeSpan.FromSeconds(15.0);
			}
		}

		// Token: 0x060148E0 RID: 84192 RVA: 0x006F1BC0 File Offset: 0x006EFDC0
		public override Task<Struct987> vmethod_0(CancellationToken token)
		{
			Class2723.Class2727.Struct981 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Struct987>.Create();
			@struct.class2727_0 = this;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class2723.Class2727.Struct981>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0401136C RID: 70508
		[CompilerGenerated]
		[NonSerialized]
		public string String_0_1;

		// Token: 0x0401136D RID: 70509
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x02003ABE RID: 15038
		[CompilerGenerated]
		[Serializable]
		public class Class2733
		{
			// Token: 0x060161BD RID: 90557 RVA: 0x00269BBB File Offset: 0x00267DBB
			public bool method_0(IPAddress ip)
			{
				return ip.AddressFamily == AddressFamily.InterNetwork;
			}

			// Token: 0x04012C2C RID: 76844
			public static readonly Class2723.Class2727.Class2733 class2733_0 = new Class2723.Class2727.Class2733();

			// Token: 0x04012C2D RID: 76845
			public static Func<IPAddress, bool> func_0;
		}
	}

	// Token: 0x0200339F RID: 13215
	public class Class2728 : Class2723.Class2724
	{
		// Token: 0x17003381 RID: 13185
		// (get) Token: 0x060148E2 RID: 84194 RVA: 0x00257241 File Offset: 0x00255441
		public static Class2723.Class2728 Class2728_0
		{
			get
			{
				return new Class2723.Class2728
				{
					EDiagnosisSource_0 = EDiagnosisSource.UnityWebRequestHttps,
					String_0 = Class2723.String_0
				};
			}
		}

		// Token: 0x17003382 RID: 13186
		// (get) Token: 0x060148E3 RID: 84195 RVA: 0x0025725A File Offset: 0x0025545A
		public static Class2723.Class2728 Class2728_1
		{
			get
			{
				return new Class2723.Class2728
				{
					EDiagnosisSource_0 = EDiagnosisSource.UnityWebRequestHttp,
					String_0 = Class2723.String_1
				};
			}
		}

		// Token: 0x17003383 RID: 13187
		// (get) Token: 0x060148E4 RID: 84196 RVA: 0x00257273 File Offset: 0x00255473
		// (set) Token: 0x060148E5 RID: 84197 RVA: 0x0025727B File Offset: 0x0025547B
		public string String_0 { get; set; }

		// Token: 0x17003384 RID: 13188
		// (get) Token: 0x060148E6 RID: 84198 RVA: 0x00257284 File Offset: 0x00255484
		public static int Int32_0
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x060148E7 RID: 84199 RVA: 0x006F1C0C File Offset: 0x006EFE0C
		public override Task<Struct987> vmethod_0(CancellationToken token)
		{
			Class2723.Class2728.Struct982 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Struct987>.Create();
			@struct.class2728_0 = this;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class2723.Class2728.Struct982>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0401136E RID: 70510
		[CompilerGenerated]
		[NonSerialized]
		public string String_0_1;

		// Token: 0x02003AC0 RID: 15040
		[CompilerGenerated]
		public class Class2734
		{
			// Token: 0x060161C1 RID: 90561 RVA: 0x00739FAC File Offset: 0x007381AC
			public void method_0()
			{
				try
				{
					this.stringBuilder.AppendLine("diagnostics canceled");
					this.request.Abort();
				}
				catch (Exception)
				{
				}
			}

			// Token: 0x04012C38 RID: 76856
			public StringBuilder stringBuilder;

			// Token: 0x04012C39 RID: 76857
			public UnityWebRequest request;
		}
	}

	// Token: 0x020033A0 RID: 13216
	public class Class2729 : Class2723.Class2724
	{
		// Token: 0x17003385 RID: 13189
		// (get) Token: 0x060148E9 RID: 84201 RVA: 0x00257290 File Offset: 0x00255490
		public static Class2723.Class2729 Class2729_0
		{
			get
			{
				return new Class2723.Class2729
				{
					EDiagnosisSource_0 = EDiagnosisSource.WebRequestHttps,
					String_0 = Class2723.String_0
				};
			}
		}

		// Token: 0x17003386 RID: 13190
		// (get) Token: 0x060148EA RID: 84202 RVA: 0x002572A9 File Offset: 0x002554A9
		public static Class2723.Class2729 Class2729_1
		{
			get
			{
				return new Class2723.Class2729
				{
					EDiagnosisSource_0 = EDiagnosisSource.WebRequestHttp,
					String_0 = Class2723.String_1
				};
			}
		}

		// Token: 0x17003387 RID: 13191
		// (get) Token: 0x060148EB RID: 84203 RVA: 0x002572C2 File Offset: 0x002554C2
		// (set) Token: 0x060148EC RID: 84204 RVA: 0x002572CA File Offset: 0x002554CA
		public string String_0 { get; set; }

		// Token: 0x060148ED RID: 84205 RVA: 0x006F1C58 File Offset: 0x006EFE58
		public override Task<Struct987> vmethod_0(CancellationToken token)
		{
			Class2723.Class2729.Struct983 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Struct987>.Create();
			@struct.class2729_0 = this;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class2723.Class2729.Struct983>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0401136F RID: 70511
		[CompilerGenerated]
		[NonSerialized]
		public string String_0_1;

		// Token: 0x02003AC2 RID: 15042
		[CompilerGenerated]
		public class Class2735
		{
			// Token: 0x060161C5 RID: 90565 RVA: 0x0073A3B4 File Offset: 0x007385B4
			public void method_0()
			{
				try
				{
					this.stringBuilder.AppendLine("diagnostics canceled");
					this.request.Abort();
				}
				catch (Exception)
				{
				}
			}

			// Token: 0x04012C42 RID: 76866
			public StringBuilder stringBuilder;

			// Token: 0x04012C43 RID: 76867
			public HttpWebRequest request;
		}
	}

	// Token: 0x020033A1 RID: 13217
	[CompilerGenerated]
	public class Class2736
	{
		// Token: 0x060148F0 RID: 84208 RVA: 0x002572E3 File Offset: 0x002554E3
		public void method_0()
		{
			this.cancellationSource.Cancel();
		}

		// Token: 0x060148F1 RID: 84209 RVA: 0x002572F0 File Offset: 0x002554F0
		public void method_1()
		{
			this.cancellationSource.Cancel();
		}

		// Token: 0x04011370 RID: 70512
		public CancellationTokenSource cancellationSource;
	}
}
