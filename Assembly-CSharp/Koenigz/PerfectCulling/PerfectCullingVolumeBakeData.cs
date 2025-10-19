using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BD2 RID: 3026
	[CreateAssetMenu]
	[PreferBinarySerialization]
	public class PerfectCullingVolumeBakeData : PerfectCullingBakeData
	{
		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06005E4D RID: 24141 RVA: 0x003F89E8 File Offset: 0x003F6BE8
		public int RuntimeAssetSize
		{
			get
			{
				if (this.runtimeAssetSize == -1)
				{
					int num = 0;
					foreach (PerfectCullingVolumeBakeData.VisibilitySet visibilitySet in this.data)
					{
						num += visibilitySet.compressed.Length;
						num += 2;
					}
					this.runtimeAssetSize = num;
				}
				return this.runtimeAssetSize;
			}
		}

		// Token: 0x06005E4E RID: 24142 RVA: 0x001B7057 File Offset: 0x001B5257
		public void SetVolumeBakeData(Vector3 cellSize, Vector3 cellCount)
		{
			this.originalCellSize = cellSize;
			this.cellSize = cellSize;
			this.cellCount = cellCount;
		}

		// Token: 0x06005E4F RID: 24143 RVA: 0x003F8A3C File Offset: 0x003F6C3C
		public override void PrepareForBake(PerfectCullingBakingBehaviour bakingBehaviour)
		{
			this.orientation = bakingBehaviour.transform.rotation;
			this.data = new PerfectCullingVolumeBakeData.VisibilitySet[bakingBehaviour.GetSamplingPositions(Space.Self).Count];
			this.rawData = new PerfectCullingVolumeBakeData.RawData[this.data.Length];
			this.maxStoredIndex = -1;
			this.numberOfGroups = bakingBehaviour.bakeGroups.Length;
		}

		// Token: 0x06005E50 RID: 24144 RVA: 0x001B706E File Offset: 0x001B526E
		public override ushort[] GetRawData(int index)
		{
			if (this.rawData[index].uncompressed == null)
			{
				return Array.Empty<ushort>();
			}
			return this.rawData[index].uncompressed;
		}

		// Token: 0x06005E51 RID: 24145 RVA: 0x003F8A9C File Offset: 0x003F6C9C
		public override void SetRawData(int index, ushort[] indices)
		{
			if (indices != null && indices.Length != 0)
			{
				this.rawData[index] = new PerfectCullingVolumeBakeData.RawData
				{
					uncompressed = indices
				};
				foreach (ushort a in this.rawData[index].uncompressed)
				{
					this.maxStoredIndex = Mathf.Max((int)a, this.maxStoredIndex);
				}
				return;
			}
			this.rawData[index] = new PerfectCullingVolumeBakeData.RawData
			{
				uncompressed = Array.Empty<ushort>()
			};
			this.maxStoredIndex = 0;
		}

		// Token: 0x06005E52 RID: 24146 RVA: 0x003F8B2C File Offset: 0x003F6D2C
		public unsafe override void SetRawDataMT(int index, int* buffer, int count)
		{
			if (count == 0)
			{
				this.rawData[index] = new PerfectCullingVolumeBakeData.RawData
				{
					uncompressed = Array.Empty<ushort>()
				};
				this.maxStoredIndex = 0;
				return;
			}
			ushort[] array = new ushort[count];
			for (int i = 0; i < count; i++)
			{
				ushort num = (ushort)buffer[i];
				array[i] = num;
				this.maxStoredIndex = Mathf.Max((int)num, this.maxStoredIndex);
			}
			this.rawData[index] = new PerfectCullingVolumeBakeData.RawData
			{
				uncompressed = array
			};
		}

		// Token: 0x06005E53 RID: 24147 RVA: 0x003F8BB4 File Offset: 0x003F6DB4
		public override void SetRawData(int index, GClass1210 indices)
		{
			if (indices == null)
			{
				this.rawData[index] = new PerfectCullingVolumeBakeData.RawData
				{
					uncompressed = Array.Empty<ushort>()
				};
				this.maxStoredIndex = 0;
				return;
			}
			ushort[] bufferCopy = indices.BufferCopy;
			this.rawData[index] = new PerfectCullingVolumeBakeData.RawData
			{
				uncompressed = bufferCopy
			};
			foreach (ushort a in bufferCopy)
			{
				this.maxStoredIndex = Mathf.Max((int)a, this.maxStoredIndex);
			}
		}

		// Token: 0x06005E54 RID: 24148 RVA: 0x003F8C3C File Offset: 0x003F6E3C
		public void method_0(int index, ushort[] indices)
		{
			if (indices.Length == 0)
			{
				return;
			}
			List<int> list = new List<int>();
			PerfectCullingVolumeBakeData.smethod_0((int)indices[0], list);
			for (int i = 1; i < indices.Length; i++)
			{
				PerfectCullingVolumeBakeData.smethod_0((int)(indices[i] - indices[i - 1]), list);
			}
			PerfectCullingVolumeBakeData.gclass1232_0.Reset();
			for (int j = 0; j < list.Count; j++)
			{
				int num;
				if (list[j] <= 1)
				{
					num = 0;
				}
				else if (list[j] <= 3)
				{
					num = 1;
				}
				else if (list[j] <= 7)
				{
					num = 2;
				}
				else
				{
					if (list[j] > 15)
					{
						throw new Exception("Hmm");
					}
					num = 3;
				}
				PerfectCullingVolumeBakeData.gclass1232_0.Write((uint)num, 2);
				PerfectCullingVolumeBakeData.gclass1232_0.Write((uint)list[j], (int)PerfectCullingVolumeBakeData.BITS[num]);
			}
			PerfectCullingVolumeBakeData.gclass1232_0.Flush();
			byte[] array = new byte[PerfectCullingVolumeBakeData.gclass1232_0.Length];
			Array.Copy(PerfectCullingVolumeBakeData.gclass1232_0.Buffer, array, PerfectCullingVolumeBakeData.gclass1232_0.Length);
			this.data[index] = new PerfectCullingVolumeBakeData.VisibilitySet
			{
				compressed = array,
				numDeltaValues = (ushort)list.Count
			};
			List<ushort> list2 = new List<ushort>();
			this.SampleAtIndex(index, list2);
			if (indices.Length != list2.Count)
			{
				throw new Exception("Length mismatch: " + indices.Length.ToString() + " vs " + list2.Count.ToString());
			}
			for (int k = 0; k < indices.Length; k++)
			{
				if (indices[k] != list2[k])
				{
					throw new Exception(string.Concat(new string[]
					{
						"Mismatch ",
						indices[k].ToString(),
						" ",
						list2[k].ToString(),
						" @ index ",
						index.ToString(),
						" : ",
						k.ToString(),
						" - Maybe the array was unsorted?"
					}));
				}
			}
		}

		// Token: 0x06005E55 RID: 24149 RVA: 0x003F8E4C File Offset: 0x003F704C
		public override void CompleteBake()
		{
			if (this.rawData != null && this.rawData.Length != 0)
			{
				this.data = new PerfectCullingVolumeBakeData.VisibilitySet[this.rawData.Length];
				for (int i = 0; i < this.rawData.Length; i++)
				{
					GClass1227.ListUshort.Clear();
					GClass1227.ListUshort.AddRange(this.rawData[i].uncompressed);
					GClass1227.ListUshort.Sort();
					this.method_0(i, GClass1227.ListUshort.ToArray());
				}
				this.rawData = null;
				return;
			}
		}

		// Token: 0x06005E56 RID: 24150 RVA: 0x003F8ED8 File Offset: 0x003F70D8
		public void MergeDownsample()
		{
			PerfectCullingVolumeBakeData.Class836 @class = new PerfectCullingVolumeBakeData.Class836();
			@class.perfectCullingVolumeBakeData_0 = this;
			if (this.cellCount.x == 1f && this.cellCount.y == 1f && this.cellCount.z == 1f)
			{
				UnityEngine.Debug.LogWarning("Unable to downsample any further.");
				return;
			}
			@class.tmpBakeData = ScriptableObject.CreateInstance<PerfectCullingVolumeBakeData>();
			@class.OptimizedCellSize = new Vector3Int(2, 2, 2);
			Vector3Int vector3Int = new Vector3Int((int)((this.cellCount.x % (float)@class.OptimizedCellSize.x == 0f) ? this.cellCount.x : (this.cellCount.x + (float)@class.OptimizedCellSize.x - this.cellCount.x % (float)@class.OptimizedCellSize.x)), (int)((this.cellCount.y % (float)@class.OptimizedCellSize.y == 0f) ? this.cellCount.y : (this.cellCount.y + (float)@class.OptimizedCellSize.y - this.cellCount.y % (float)@class.OptimizedCellSize.y)), (int)((this.cellCount.z % (float)@class.OptimizedCellSize.z == 0f) ? this.cellCount.z : (this.cellCount.z + (float)@class.OptimizedCellSize.z - this.cellCount.z % (float)@class.OptimizedCellSize.z)));
			@class.optDim = new Vector3Int(vector3Int.x / @class.OptimizedCellSize.x, vector3Int.y / @class.OptimizedCellSize.y, vector3Int.z / @class.OptimizedCellSize.z);
			@class.tmpBakeData.rawData = new PerfectCullingVolumeBakeData.RawData[@class.optDim.x * @class.optDim.y * @class.optDim.z];
			@class.tmpBakeData.cellCount = @class.optDim;
			@class.tmpBakeData.cellSize = new Vector3(this.cellSize.x * (float)@class.OptimizedCellSize.x, this.cellSize.y * (float)@class.OptimizedCellSize.y, this.cellSize.z * (float)@class.OptimizedCellSize.z);
			int num = Mathf.CeilToInt(this.cellCount.x * this.cellCount.y * this.cellCount.z);
			IEnumerable<IGrouping<int, int>> source = Enumerable.Range(0, num).GroupBy(new Func<int, int>(PerfectCullingVolumeBakeData.Class835.class835_0.method_0));
			@class.processedElementCount = 0;
			Task task = Task.WhenAll(source.Select(new Func<IGrouping<int, int>, Task>(@class.method_0)));
			TaskAwaiter awaiter = task.GetAwaiter();
			int num2 = 0;
			while (num2 != num && !task.Wait(100))
			{
				num2 = Interlocked.CompareExchange(ref @class.processedElementCount, 0, 0);
			}
			awaiter.GetResult();
			this.rawData = @class.tmpBakeData.rawData;
			this.cellCount = @class.tmpBakeData.cellCount;
			this.cellSize = @class.tmpBakeData.cellSize;
			UnityEngine.Object.DestroyImmediate(@class.tmpBakeData);
		}

		// Token: 0x06005E57 RID: 24151 RVA: 0x003F9234 File Offset: 0x003F7434
		public override void SampleAtIndex(int index, List<ushort> indices)
		{
			PerfectCullingVolumeBakeData.gclass1231_0.Reset(this.data[index].compressed);
			ushort num = 0;
			int numDeltaValues = (int)this.data[index].numDeltaValues;
			for (int i = 0; i < numDeltaValues; i++)
			{
				uint num2 = PerfectCullingVolumeBakeData.gclass1231_0.Read(2);
				uint bits = PerfectCullingVolumeBakeData.BITS[(int)num2];
				uint num3 = PerfectCullingVolumeBakeData.gclass1231_0.Read((int)bits);
				num += (ushort)num3;
				if (num3 < 15U)
				{
					indices.Add(num);
				}
			}
		}

		// Token: 0x06005E58 RID: 24152 RVA: 0x003F92B4 File Offset: 0x003F74B4
		public void SampleAtIndexFast(int index, VisibilityIndicesClass<ushort> indices)
		{
			PerfectCullingVolumeBakeData.gclass1231_0.Reset(this.data[index].compressed);
			ushort num = 0;
			int numDeltaValues = (int)this.data[index].numDeltaValues;
			for (int i = 0; i < numDeltaValues; i++)
			{
				uint num2 = PerfectCullingVolumeBakeData.gclass1231_0.Read(2);
				uint bits = PerfectCullingVolumeBakeData.BITS[(int)num2];
				uint num3 = PerfectCullingVolumeBakeData.gclass1231_0.Read((int)bits);
				num += (ushort)num3;
				if (num3 < 15U)
				{
					indices.Add(num);
				}
			}
		}

		// Token: 0x06005E59 RID: 24153 RVA: 0x001B709A File Offset: 0x001B529A
		public override void DrawInspectorGUI()
		{
		}

		// Token: 0x06005E5C RID: 24156 RVA: 0x001B70FB File Offset: 0x001B52FB
		[CompilerGenerated]
		public static void smethod_0(int value, List<int> values)
		{
			while (value >= 15)
			{
				values.Add(15);
				value -= 15;
			}
			values.Add(value);
		}

		// Token: 0x04005361 RID: 21345
		public Vector3 cellCount;

		// Token: 0x04005362 RID: 21346
		public Vector3 cellSize;

		// Token: 0x04005363 RID: 21347
		public Vector3 originalCellSize;

		// Token: 0x04005364 RID: 21348
		public Quaternion orientation;

		// Token: 0x04005365 RID: 21349
		public PerfectCullingVolumeBakeData.VisibilitySet[] data;

		// Token: 0x04005366 RID: 21350
		public PerfectCullingVolumeBakeData.RawData[] rawData;

		// Token: 0x04005367 RID: 21351
		[NonSerialized]
		public int runtimeAssetSize = -1;

		// Token: 0x04005368 RID: 21352
		public int maxStoredIndex = -1;

		// Token: 0x04005369 RID: 21353
		public int numberOfGroups = -1;

		// Token: 0x0400536A RID: 21354
		public string volumeGuid = "";

		// Token: 0x0400536B RID: 21355
		public string groupGuid = "";

		// Token: 0x0400536C RID: 21356
		public const int MaxValue = 15;

		// Token: 0x0400536D RID: 21357
		public const int HeaderBitSize = 2;

		// Token: 0x0400536E RID: 21358
		public static uint[] BITS = new uint[]
		{
			1U,
			2U,
			3U,
			4U
		};

		// Token: 0x0400536F RID: 21359
		private static GClass1231 gclass1231_0 = new GClass1231();

		// Token: 0x04005370 RID: 21360
		private static GClass1232 gclass1232_0 = new GClass1232();

		// Token: 0x020026EC RID: 9964
		[Serializable]
		public struct VisibilitySet
		{
			// Token: 0x0400E294 RID: 58004
			public byte[] compressed;

			// Token: 0x0400E295 RID: 58005
			public ushort numDeltaValues;
		}

		// Token: 0x020026ED RID: 9965
		[Serializable]
		public struct RawData
		{
			// Token: 0x0400E296 RID: 58006
			public ushort[] uncompressed;
		}

		// Token: 0x020026EE RID: 9966
		[CompilerGenerated]
		[Serializable]
		public class Class835
		{
			// Token: 0x06011AF3 RID: 72435 RVA: 0x002380D7 File Offset: 0x002362D7
			public int method_0(int val)
			{
				return val % 32;
			}

			// Token: 0x0400E297 RID: 58007
			public static readonly PerfectCullingVolumeBakeData.Class835 class835_0 = new PerfectCullingVolumeBakeData.Class835();

			// Token: 0x0400E298 RID: 58008
			public static Func<int, int> func_0;
		}

		// Token: 0x020026EF RID: 9967
		[CompilerGenerated]
		public class Class836
		{
			// Token: 0x06011AF5 RID: 72437 RVA: 0x002380E5 File Offset: 0x002362E5
			public Task method_0(IGrouping<int, int> groups)
			{
				return Task.Run(new Func<Task>(new PerfectCullingVolumeBakeData.Class837
				{
					class836_0 = this,
					groups = groups
				}.method_0));
			}

			// Token: 0x0400E299 RID: 58009
			public PerfectCullingVolumeBakeData perfectCullingVolumeBakeData_0;

			// Token: 0x0400E29A RID: 58010
			public Vector3Int OptimizedCellSize;

			// Token: 0x0400E29B RID: 58011
			public Vector3Int optDim;

			// Token: 0x0400E29C RID: 58012
			public PerfectCullingVolumeBakeData tmpBakeData;

			// Token: 0x0400E29D RID: 58013
			public int processedElementCount;
		}

		// Token: 0x020026F0 RID: 9968
		[CompilerGenerated]
		public class Class837
		{
			// Token: 0x06011AF7 RID: 72439 RVA: 0x0066DB50 File Offset: 0x0066BD50
			public Task method_0()
			{
				PerfectCullingVolumeBakeData.Class837.Struct234 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class837_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<PerfectCullingVolumeBakeData.Class837.Struct234>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x0400E29E RID: 58014
			public IGrouping<int, int> groups;

			// Token: 0x0400E29F RID: 58015
			public PerfectCullingVolumeBakeData.Class836 class836_0;

			// Token: 0x0200395D RID: 14685
			[StructLayout(LayoutKind.Auto)]
			public struct Struct234 : IAsyncStateMachine
			{
				// Token: 0x06015A71 RID: 88689 RVA: 0x00722D0C File Offset: 0x00720F0C
				public void MoveNext()
				{
					int num = this.int_0;
					PerfectCullingVolumeBakeData.Class837 @class = this.class837_0;
					try
					{
						HashSet<ushort> hashSet = new HashSet<ushort>();
						int num2 = 0;
						IEnumerator<int> enumerator = @class.groups.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int index = enumerator.Current;
								int num3;
								int num4;
								int num5;
								GClass1225.UnflattenToXYZ(index, out num3, out num4, out num5, @class.class836_0.perfectCullingVolumeBakeData_0.cellCount);
								int x = num3 / @class.class836_0.OptimizedCellSize.x;
								int y = num4 / @class.class836_0.OptimizedCellSize.y;
								int z = num5 / @class.class836_0.OptimizedCellSize.z;
								int num6 = GClass1225.FlattenXYZDouble(x, y, z, @class.class836_0.optDim);
								hashSet.Clear();
								for (int i = -1; i <= 1; i++)
								{
									for (int j = -1; j <= 1; j++)
									{
										for (int k = -1; k <= 1; k++)
										{
											if (GClass1225.IsXYZInBounds(num3 + i, num4 + j, num5 + k, @class.class836_0.perfectCullingVolumeBakeData_0.cellCount))
											{
												int num7 = GClass1225.FlattenXYZDouble(num3 + i, num4 + j, num5 + k, @class.class836_0.perfectCullingVolumeBakeData_0.cellCount);
												if (@class.class836_0.perfectCullingVolumeBakeData_0.rawData[num7].uncompressed != null)
												{
													foreach (ushort item in @class.class836_0.perfectCullingVolumeBakeData_0.rawData[num7].uncompressed)
													{
														hashSet.Add(item);
													}
												}
											}
										}
									}
								}
								if (@class.class836_0.tmpBakeData.rawData[num6].uncompressed != null)
								{
									foreach (ushort item2 in @class.class836_0.tmpBakeData.rawData[num6].uncompressed)
									{
										hashSet.Add(item2);
									}
								}
								@class.class836_0.tmpBakeData.rawData[num6].uncompressed = hashSet.ToArray<ushort>();
								num2++;
							}
						}
						finally
						{
							if (num < 0 && enumerator != null)
							{
								enumerator.Dispose();
							}
						}
						Interlocked.Add(ref @class.class836_0.processedElementCount, num2);
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x06015A72 RID: 88690 RVA: 0x00263C02 File Offset: 0x00261E02
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x0401273D RID: 75581
				public int int_0;

				// Token: 0x0401273E RID: 75582
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x0401273F RID: 75583
				public PerfectCullingVolumeBakeData.Class837 class837_0;
			}
		}
	}
}
