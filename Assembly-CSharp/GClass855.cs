using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020006BA RID: 1722
public abstract class GClass855
{
	// Token: 0x060038BC RID: 14524 RVA: 0x0019CA0D File Offset: 0x0019AC0D
	public static bool ApproxEquals(this float value, float value2)
	{
		return Math.Abs(value - value2) < float.Epsilon;
	}

	// Token: 0x060038BD RID: 14525 RVA: 0x0019CA1E File Offset: 0x0019AC1E
	public static bool ApproxEquals(this double value, double value2)
	{
		return Math.Abs(value - value2) < 1.401298464324817E-45;
	}

	// Token: 0x060038BE RID: 14526 RVA: 0x0019CA33 File Offset: 0x0019AC33
	public static bool LowAccuracyApprox(this float value, float value2)
	{
		return Math.Abs(value - value2) < 0.001f;
	}

	// Token: 0x060038BF RID: 14527 RVA: 0x0019CA44 File Offset: 0x0019AC44
	public static bool IsZero(this float value)
	{
		return Math.Abs(value) < float.Epsilon;
	}

	// Token: 0x060038C0 RID: 14528 RVA: 0x0019CA53 File Offset: 0x0019AC53
	public static bool IsZero(this Vector2 vector)
	{
		return vector.x.IsZero() && vector.y.IsZero();
	}

	// Token: 0x060038C1 RID: 14529 RVA: 0x0019CA6F File Offset: 0x0019AC6F
	public static bool IsZero(this Vector3 vector)
	{
		return vector.x.IsZero() && vector.y.IsZero() && vector.z.IsZero();
	}

	// Token: 0x060038C2 RID: 14530 RVA: 0x0019CA98 File Offset: 0x0019AC98
	public static float Lerp(this Vector2 vector, float t)
	{
		return Mathf.Lerp(vector.x, vector.y, t);
	}

	// Token: 0x060038C3 RID: 14531 RVA: 0x0019CAAC File Offset: 0x0019ACAC
	public static bool IsZero(this double value)
	{
		return Math.Abs(value) < 1.401298464324817E-45;
	}

	// Token: 0x060038C4 RID: 14532 RVA: 0x0019CABF File Offset: 0x0019ACBF
	public static bool Positive(this double value)
	{
		return value >= 1.401298464324817E-45;
	}

	// Token: 0x060038C5 RID: 14533 RVA: 0x0019CAD0 File Offset: 0x0019ACD0
	public static bool Positive(this float value)
	{
		return value >= float.Epsilon;
	}

	// Token: 0x060038C6 RID: 14534 RVA: 0x0019CADD File Offset: 0x0019ACDD
	public static bool Negative(this double value)
	{
		return value <= -1.401298464324817E-45;
	}

	// Token: 0x060038C7 RID: 14535 RVA: 0x0019CAEE File Offset: 0x0019ACEE
	public static bool Negative(this float value)
	{
		return value <= -1E-45f;
	}

	// Token: 0x060038C8 RID: 14536 RVA: 0x0019CAFB File Offset: 0x0019ACFB
	public static bool ZeroOrNegative(this float value)
	{
		return value < float.Epsilon;
	}

	// Token: 0x060038C9 RID: 14537 RVA: 0x0019CB05 File Offset: 0x0019AD05
	public static bool ZeroOrPositive(this float value)
	{
		return value > -1E-45f;
	}

	// Token: 0x060038CA RID: 14538 RVA: 0x0019CB0F File Offset: 0x0019AD0F
	public static double Clamp01(this double value)
	{
		if (value < 0.0)
		{
			return 0.0;
		}
		if (value <= 1.0)
		{
			return value;
		}
		return 1.0;
	}

	// Token: 0x060038CB RID: 14539 RVA: 0x0019CB3E File Offset: 0x0019AD3E
	public static double Clamp(this double value, double limit1, double limit2)
	{
		if (limit1 < limit2)
		{
			value = Math.Max(value, limit1);
			value = Math.Min(value, limit2);
		}
		else
		{
			value = Math.Max(value, limit2);
			value = Math.Min(value, limit1);
		}
		return value;
	}

	// Token: 0x060038CC RID: 14540 RVA: 0x0019CB73 File Offset: 0x0019AD73
	public static Vector3 Multiply(this Vector3 multiplier1, Vector3 multiplier2)
	{
		return new Vector3(multiplier1.x * multiplier2.x, multiplier1.y * multiplier2.y, multiplier1.z * multiplier2.z);
	}

	// Token: 0x060038CD RID: 14541 RVA: 0x0019CBA1 File Offset: 0x0019ADA1
	public static Vector2 Multiply(this Vector2 multiplier1, Vector2 multiplier2)
	{
		return new Vector2(multiplier1.x * multiplier2.x, multiplier1.y * multiplier2.y);
	}

	// Token: 0x060038CE RID: 14542 RVA: 0x0019CBC2 File Offset: 0x0019ADC2
	public static Vector3 Divide(this Vector3 divisible, Vector3 divisor)
	{
		return new Vector3(divisible.x / divisor.x, divisible.y / divisor.y, divisible.z / divisor.z);
	}

	// Token: 0x060038CF RID: 14543 RVA: 0x0019CBF0 File Offset: 0x0019ADF0
	public static Vector2 Divide(this Vector2 divisible, Vector2 divisor)
	{
		return new Vector2(divisible.x / divisor.x, divisible.y / divisor.y);
	}

	// Token: 0x060038D0 RID: 14544 RVA: 0x0019CC11 File Offset: 0x0019AE11
	public static Rect Scale(this Rect rect, Vector2 scale)
	{
		return new Rect(rect.x * scale.x, rect.y * scale.y, rect.width * scale.x, rect.height * scale.y);
	}

	// Token: 0x060038D1 RID: 14545 RVA: 0x0034E980 File Offset: 0x0034CB80
	public static Vector3 Clamp(this Vector3 vector, Vector3 min, Vector3 max)
	{
		return new Vector3(Mathf.Clamp(vector.x, Mathf.Min(min.x, max.x), Mathf.Max(min.x, max.x)), Mathf.Clamp(vector.y, Mathf.Min(min.y, max.y), Mathf.Max(min.y, max.y)), Mathf.Clamp(vector.z, Mathf.Min(min.z, max.z), Mathf.Max(min.z, max.z)));
	}

	// Token: 0x060038D2 RID: 14546 RVA: 0x0019CC50 File Offset: 0x0019AE50
	public static Vector3 DeltaAngle(this Vector3 from, Vector3 to)
	{
		return new Vector3(Mathf.DeltaAngle(from.x, to.x), Mathf.DeltaAngle(from.y, to.y), Mathf.DeltaAngle(from.z, to.z));
	}

	// Token: 0x060038D3 RID: 14547 RVA: 0x0019CC8A File Offset: 0x0019AE8A
	public static Vector3 Ceil(this Vector3 vector)
	{
		return new Vector3(Mathf.Ceil(vector.x), Mathf.Ceil(vector.y), Mathf.Ceil(vector.z));
	}

	// Token: 0x060038D4 RID: 14548 RVA: 0x0019CCB2 File Offset: 0x0019AEB2
	public static Vector2 Ceil(this Vector2 vector)
	{
		return vector.Ceil();
	}

	// Token: 0x060038D5 RID: 14549 RVA: 0x0034EA1C File Offset: 0x0034CC1C
	public static T GetRandomItem<T>(this List<T> list, T excludedItem)
	{
		if (list == null)
		{
			return default(T);
		}
		int count = list.Count;
		if (count == 0)
		{
			return default(T);
		}
		if (count == 1)
		{
			return list[0];
		}
		int num = 0;
		T result;
		for (;;)
		{
			int index = UnityEngine.Random.Range(0, count);
			result = list[index];
			num++;
			if (result.Equals(excludedItem))
			{
				if (num != 100)
				{
					break;
				}
			}
		}
		return result;
	}

	// Token: 0x060038D6 RID: 14550 RVA: 0x0034EA94 File Offset: 0x0034CC94
	public static T GetRandomItem<T>(this List<T> list)
	{
		if (list != null && list.Count != 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			return list[index];
		}
		return default(T);
	}

	// Token: 0x060038D7 RID: 14551 RVA: 0x0019CCC4 File Offset: 0x0019AEC4
	public static double ExactLength(this AudioClip clip)
	{
		return (double)clip.samples / (double)clip.frequency;
	}

	// Token: 0x060038D8 RID: 14552 RVA: 0x0034EACC File Offset: 0x0034CCCC
	public static Func<object, T> smethod_0<T>(MethodInfo methodInfo)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "obj");
		UnaryExpression arg = Expression.Convert(parameterExpression, methodInfo.GetParameters().First<ParameterInfo>().ParameterType);
		return Expression.Lambda<Func<object, T>>(Expression.Call(methodInfo, arg), new ParameterExpression[]
		{
			parameterExpression
		}).Compile();
	}

	// Token: 0x060038D9 RID: 14553 RVA: 0x0034EB20 File Offset: 0x0034CD20
	public static Action<object, T> smethod_1<T>(MethodInfo methodInfo)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "obj");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(T), "value");
		UnaryExpression arg = Expression.Convert(parameterExpression, methodInfo.GetParameters().First<ParameterInfo>().ParameterType);
		UnaryExpression arg2 = Expression.Convert(parameterExpression2, methodInfo.GetParameters().Last<ParameterInfo>().ParameterType);
		return Expression.Lambda<Action<object, T>>(Expression.Call(methodInfo, arg, arg2), new ParameterExpression[]
		{
			parameterExpression,
			parameterExpression2
		}).Compile();
	}

	// Token: 0x060038DA RID: 14554 RVA: 0x0034EBA8 File Offset: 0x0034CDA8
	public static IEnumerable<T> TakeLast<T>(this IEnumerable<T> collection, int n)
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		if (n < 0)
		{
			throw new ArgumentOutOfRangeException("n", "n must be 0 or greater");
		}
		LinkedList<T> linkedList = new LinkedList<T>();
		foreach (T value in collection)
		{
			linkedList.AddLast(value);
			if (linkedList.Count > n)
			{
				linkedList.RemoveFirst();
			}
		}
		return linkedList;
	}

	// Token: 0x060038DB RID: 14555 RVA: 0x0034EC2C File Offset: 0x0034CE2C
	public static Func<TOBjectType, TValueType> CreateGetter<TOBjectType, TValueType>(FieldInfo fieldInfo)
	{
		Type typeFromHandle = typeof(TValueType);
		Type typeFromHandle2 = typeof(TOBjectType);
		return (Func<TOBjectType, TValueType>)GClass855.CreateGetterFieldDynamicMethod(fieldInfo, typeFromHandle2, typeFromHandle).CreateDelegate(typeof(Func<TOBjectType, TValueType>));
	}

	// Token: 0x060038DC RID: 14556 RVA: 0x0034EC6C File Offset: 0x0034CE6C
	public static Func<object, TValueType> CreateGetter<TValueType>(FieldInfo fieldInfo, Type objectType)
	{
		Type typeFromHandle = typeof(TValueType);
		return GClass855.smethod_0<TValueType>(GClass855.CreateGetterFieldDynamicMethod(fieldInfo, objectType, typeFromHandle).GetBaseDefinition());
	}

	// Token: 0x060038DD RID: 14557 RVA: 0x0034EC98 File Offset: 0x0034CE98
	public static DynamicMethod CreateGetterFieldDynamicMethod(FieldInfo fieldInfo, Type objectType, Type valueType)
	{
		DynamicMethod dynamicMethod = new DynamicMethod(fieldInfo.ReflectedType.FullName + ".get_" + fieldInfo.Name, valueType, new Type[]
		{
			objectType
		}, true);
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		if (fieldInfo.IsStatic)
		{
			ilgenerator.Emit(OpCodes.Ldsfld, fieldInfo);
		}
		else
		{
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Ldfld, fieldInfo);
		}
		ilgenerator.Emit(OpCodes.Ret);
		return dynamicMethod;
	}

	// Token: 0x060038DE RID: 14558 RVA: 0x0034ED10 File Offset: 0x0034CF10
	public static List<Transform> GetChildsName(Transform transform, string name, bool onlyActive = true)
	{
		List<Transform> list = new List<Transform>();
		foreach (object obj in transform)
		{
			Transform transform2 = (Transform)obj;
			if (transform2.name.Contains(name))
			{
				if (onlyActive)
				{
					if (transform2.gameObject.activeSelf)
					{
						list.Add(transform2);
					}
				}
				else
				{
					list.Add(transform2);
				}
			}
		}
		return list;
	}

	// Token: 0x060038DF RID: 14559 RVA: 0x0034ED94 File Offset: 0x0034CF94
	public static Transform GetChildName(Transform transform, string name, string nocontains = "")
	{
		foreach (object obj in transform)
		{
			Transform transform2 = (Transform)obj;
			if (transform2.name.Contains(name) && transform2.gameObject.activeSelf)
			{
				if (nocontains.Length <= 0)
				{
					return transform2;
				}
				if (!transform2.name.Contains(nocontains))
				{
					return transform2;
				}
			}
		}
		return null;
	}

	// Token: 0x060038E0 RID: 14560 RVA: 0x0034EE20 File Offset: 0x0034D020
	public static bool IsCloseDebug(Vector3 v, float x, float z)
	{
		float num = 0.1f;
		return v.x > x - num && v.x < x + num && v.z > z - num && v.z < z + num;
	}

	// Token: 0x060038E1 RID: 14561 RVA: 0x0034EE64 File Offset: 0x0034D064
	public static bool IsCloseDebug(Vector3 v, float x, float y, float z)
	{
		float num = 0.1f;
		return v.x > x - num && v.x < x + num && v.z > z - num && v.z < z + num && v.y > y - num && v.y < y + num;
	}

	// Token: 0x060038E2 RID: 14562 RVA: 0x0034EEBC File Offset: 0x0034D0BC
	public static Action<TOBjectType, TValueType> CreateSetter<TOBjectType, TValueType>(FieldInfo field)
	{
		Type typeFromHandle = typeof(TOBjectType);
		Type typeFromHandle2 = typeof(TValueType);
		return (Action<TOBjectType, TValueType>)GClass855.smethod_2(field, typeFromHandle, typeFromHandle2).CreateDelegate(typeof(Action<TOBjectType, TValueType>));
	}

	// Token: 0x060038E3 RID: 14563 RVA: 0x0034EEFC File Offset: 0x0034D0FC
	public static Action<object, TValueType> CreateSetter<TValueType>(FieldInfo field, Type objectType)
	{
		Type typeFromHandle = typeof(TValueType);
		return GClass855.smethod_1<TValueType>(GClass855.smethod_2(field, objectType, typeFromHandle).GetBaseDefinition());
	}

	// Token: 0x060038E4 RID: 14564 RVA: 0x0034EF28 File Offset: 0x0034D128
	public static DynamicMethod smethod_2(FieldInfo field, Type objType, Type valueType)
	{
		DynamicMethod dynamicMethod = new DynamicMethod(field.ReflectedType.FullName + ".set_" + field.Name, null, new Type[]
		{
			objType,
			valueType
		}, true);
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		if (field.IsStatic)
		{
			ilgenerator.Emit(OpCodes.Ldarg_1);
			ilgenerator.Emit(OpCodes.Stsfld, field);
		}
		else
		{
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Ldarg_1);
			ilgenerator.Emit(OpCodes.Stfld, field);
		}
		ilgenerator.Emit(OpCodes.Ret);
		return dynamicMethod;
	}

	// Token: 0x060038E5 RID: 14565 RVA: 0x0019CCD5 File Offset: 0x0019AED5
	public static IEnumerable<T> SingleItemAsEnumerable<T>(this T item)
	{
		GClass855.Class477<T> @class = new GClass855.Class477<T>(-2);
		@class.gparam_2 = item;
		return @class;
	}

	// Token: 0x060038E6 RID: 14566 RVA: 0x0034EFBC File Offset: 0x0034D1BC
	public static float RandomNormal(float min, float max)
	{
		double num = 3.5;
		double num2;
		while ((num2 = GClass855.BoxMuller((double)min + (double)(max - min) / 2.0, (double)(max - min) / 2.0 / num)) > (double)max || num2 < (double)min)
		{
		}
		return (float)num2;
	}

	// Token: 0x060038E7 RID: 14567 RVA: 0x0019CCE5 File Offset: 0x0019AEE5
	public static double BoxMuller(double mean, double standard_deviation)
	{
		return mean + GClass855.BoxMuller() * standard_deviation;
	}

	// Token: 0x060038E8 RID: 14568 RVA: 0x0034F00C File Offset: 0x0034D20C
	public static double BoxMuller()
	{
		if (GClass855.Bool_1)
		{
			GClass855.Bool_1 = false;
			return GClass855.Double_0;
		}
		double num;
		double num2;
		double num3;
		do
		{
			num = 2.0 * GClass855.Random_0.NextDouble() - 1.0;
			num2 = 2.0 * GClass855.Random_0.NextDouble() - 1.0;
			num3 = num * num + num2 * num2;
		}
		while (num3 >= 1.0 || num3 == 0.0);
		num3 = Math.Sqrt(-2.0 * Math.Log(num3) / num3);
		GClass855.Double_0 = num2 * num3;
		GClass855.Bool_1 = true;
		return num * num3;
	}

	// Token: 0x060038E9 RID: 14569 RVA: 0x0034F0B8 File Offset: 0x0034D2B8
	public static bool RemoveFromQueue<T>(T item, Queue<T> q)
	{
		bool result = false;
		Queue<T> queue = new Queue<T>();
		while (q.Count > 0)
		{
			T item2 = q.Dequeue();
			if (item2.Equals(item))
			{
				result = true;
			}
			else
			{
				queue.Enqueue(item2);
			}
		}
		while (queue.Count > 0)
		{
			q.Enqueue(queue.Dequeue());
		}
		return result;
	}

	// Token: 0x060038EA RID: 14570 RVA: 0x0034F118 File Offset: 0x0034D318
	public static Mesh MakeFullScreenMesh(Camera cam)
	{
		Mesh mesh = new Mesh
		{
			name = "Utils MakeFullScreenMesh"
		};
		cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
		Vector3[] vertices = new Vector3[]
		{
			cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)),
			cam.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)),
			cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)),
			cam.ViewportToWorldPoint(new Vector3(1f, 1f, 0f))
		};
		mesh.vertices = vertices;
		Vector2[] uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		mesh.uv = uv;
		int[] triangles = new int[]
		{
			2,
			1,
			0,
			2,
			3,
			1
		};
		mesh.triangles = triangles;
		return mesh;
	}

	// Token: 0x060038EB RID: 14571 RVA: 0x0019CCF0 File Offset: 0x0019AEF0
	public static void ProcessException(Exception exception)
	{
		Debug.LogException(exception);
	}

	// Token: 0x060038EC RID: 14572 RVA: 0x0034F264 File Offset: 0x0034D464
	public static string LoadTextResource(string name)
	{
		TextAsset textAsset = GClass861.Load<TextAsset>(name);
		if (textAsset == null)
		{
			return null;
		}
		string text = textAsset.text;
		Resources.UnloadAsset(textAsset);
		return text;
	}

	// Token: 0x060038ED RID: 14573 RVA: 0x0034F294 File Offset: 0x0034D494
	public static bool IsOnNavMesh(Vector3 v, float dist = 0.04f)
	{
		NavMeshHit navMeshHit;
		NavMesh.SamplePosition(v, out navMeshHit, dist, -1);
		return navMeshHit.hit;
	}

	// Token: 0x060038EE RID: 14574 RVA: 0x0019CCF8 File Offset: 0x0019AEF8
	public static bool IsDisplayChildCount(this EViewListType type)
	{
		return type == EViewListType.RequirementsWindow || type == EViewListType.Handbook || type == EViewListType.WishList || type == EViewListType.WeaponBuild;
	}

	// Token: 0x060038EF RID: 14575 RVA: 0x0019CD0C File Offset: 0x0019AF0C
	public static bool IsUpdateChildStatus(this EViewListType type)
	{
		return type == EViewListType.AllOffers || type == EViewListType.MyOffers || type == EViewListType.WishList || type == EViewListType.WeaponBuild;
	}

	// Token: 0x060038F0 RID: 14576 RVA: 0x0019CD1F File Offset: 0x0019AF1F
	public static void SetCanvasRestriction(this CanvasScaler scaler, float scaleFactor)
	{
		if (scaler == null)
		{
			return;
		}
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
		scaler.referencePixelsPerUnit = 100f;
		scaler.scaleFactor = scaleFactor;
	}

	// Token: 0x060038F1 RID: 14577 RVA: 0x0019CD44 File Offset: 0x0019AF44
	public static bool IsIdBased(this EFilterType type)
	{
		return type == EFilterType.FilterSearch || type == EFilterType.LinkedSearch || type == EFilterType.NeededSearch || type == EFilterType.BuildItems || type == EFilterType.OfferId;
	}

	// Token: 0x060038F2 RID: 14578 RVA: 0x0034F2B4 File Offset: 0x0034D4B4
	public static Task<IResult> LoadAndAssignSprite(this GInterface221 session, string url, Image image, bool resetImage, CancellationToken cancellationToken)
	{
		GClass855.Struct86 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.session = session;
		@struct.url = url;
		@struct.image = image;
		@struct.resetImage = resetImage;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass855.Struct86>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060038F3 RID: 14579 RVA: 0x0034F318 File Offset: 0x0034D518
	public static Task<Sprite> LoadIconSprite(GInterface221 session, string imageUrl)
	{
		GClass855.Struct87 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Sprite>.Create();
		@struct.session = session;
		@struct.imageUrl = imageUrl;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass855.Struct87>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060038F4 RID: 14580 RVA: 0x0019CD5C File Offset: 0x0019AF5C
	public static void UnloadAssetFromBundle(AssetBundle bundle)
	{
		bundle.Unload(true);
	}

	// Token: 0x060038F5 RID: 14581 RVA: 0x0034F364 File Offset: 0x0034D564
	public static void ClearTransform(this Transform t)
	{
		foreach (object obj in t)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
	}

	// Token: 0x060038F6 RID: 14582 RVA: 0x0034F3BC File Offset: 0x0034D5BC
	public static void ClearTransformImmediate(this Transform t)
	{
		List<Transform> list = new List<Transform>();
		foreach (object obj in t)
		{
			Transform item = (Transform)obj;
			list.Add(item);
		}
		Transform[] array = list.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate(array[i].gameObject);
		}
	}

	// Token: 0x060038F7 RID: 14583 RVA: 0x0019CD65 File Offset: 0x0019AF65
	public static float AngOfNormazedVectors(Vector3 a, Vector3 b)
	{
		return Mathf.Acos(a.x * b.x + a.y * b.y + a.z * b.z) * 57.29578f;
	}

	// Token: 0x060038F8 RID: 14584 RVA: 0x0019CD9B File Offset: 0x0019AF9B
	public static float AngOfNormazedVectorsCoef(Vector3 a, Vector3 b)
	{
		return a.x * b.x + a.y * b.y + a.z * b.z;
	}

	// Token: 0x060038F9 RID: 14585 RVA: 0x0019CDC6 File Offset: 0x0019AFC6
	public static bool IsAngLessNormalized(Vector3 a, Vector3 b, float cos)
	{
		return a.x * b.x + a.y * b.y + a.z * b.z > cos;
	}

	// Token: 0x060038FA RID: 14586 RVA: 0x0034F444 File Offset: 0x0034D644
	public static Vector3 NormalizeFast(Vector3 v)
	{
		float num = (float)Math.Sqrt((double)(v.x * v.x + v.y * v.y + v.z * v.z));
		return new Vector3(v.x / num, v.y / num, v.z / num);
	}

	// Token: 0x060038FB RID: 14587 RVA: 0x0034F4A0 File Offset: 0x0034D6A0
	public static Vector3 NormalizeFastSelf(Vector3 v)
	{
		float num = (float)Math.Sqrt((double)(v.x * v.x + v.y * v.y + v.z * v.z));
		v.x /= num;
		v.y /= num;
		v.z /= num;
		return v;
	}

	// Token: 0x060038FC RID: 14588 RVA: 0x0034F50C File Offset: 0x0034D70C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void NormalizeFastSelf(ref Vector3 v)
	{
		float num = Mathf.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z);
		v *= 1f / num;
	}

	// Token: 0x060038FD RID: 14589 RVA: 0x0019CDF4 File Offset: 0x0019AFF4
	public static bool IsOdd(int value)
	{
		return value % 2 != 0;
	}

	// Token: 0x060038FE RID: 14590 RVA: 0x0019CDFC File Offset: 0x0019AFFC
	public static Vector3 Rotate90(Vector3 n, GClass855.SideTurn side)
	{
		if (side == GClass855.SideTurn.left)
		{
			return new Vector3(-n.z, n.y, n.x);
		}
		return new Vector3(n.z, n.y, -n.x);
	}

	// Token: 0x060038FF RID: 14591 RVA: 0x0034F560 File Offset: 0x0034D760
	public static Vector3 RotateVectorOnAngToZ(Vector3 d, float angDegree)
	{
		Vector3 vector = GClass855.NormalizeFastSelf(d);
		float f = 0.017453292f * angDegree;
		float num = Mathf.Cos(f);
		float y = Mathf.Sin(f);
		return new Vector3(vector.x * num, y, vector.z * num);
	}

	// Token: 0x06003900 RID: 14592 RVA: 0x0034F5A0 File Offset: 0x0034D7A0
	public static Vector3 RotateOnAngUp(Vector3 b, float angDegree)
	{
		float f = angDegree * 0.017453292f;
		float num = Mathf.Sin(f);
		float num2 = Mathf.Cos(f);
		float x = b.x * num2 - b.z * num;
		float z = b.z * num2 + b.x * num;
		return new Vector3(x, 0f, z);
	}

	// Token: 0x06003901 RID: 14593 RVA: 0x0034F5F0 File Offset: 0x0034D7F0
	public static Vector2 RotateOnAng(Vector2 b, float a)
	{
		float f = a * 0.017453292f;
		float num = Mathf.Sin(f);
		float num2 = Mathf.Cos(f);
		float x = b.x * num2 - b.y * num;
		float y = b.y * num2 + b.x * num;
		return new Vector2(x, y);
	}

	// Token: 0x06003902 RID: 14594 RVA: 0x0019CE32 File Offset: 0x0019B032
	public static Action Bind<T>(Action<T> action, T value)
	{
		GClass855.Class469<T> @class = new GClass855.Class469<T>();
		@class.action = action;
		@class.value = value;
		return new Action(@class.method_0);
	}

	// Token: 0x06003903 RID: 14595 RVA: 0x0019CE52 File Offset: 0x0019B052
	public static Action<T2> Bind<T1, T2>(Action<T1, T2> action, T1 value1)
	{
		GClass855.Class470<T1, T2> @class = new GClass855.Class470<T1, T2>();
		@class.action = action;
		@class.value1 = value1;
		return new Action<T2>(@class.method_0);
	}

	// Token: 0x06003904 RID: 14596 RVA: 0x0019CE72 File Offset: 0x0019B072
	public static Action Bind<T1, T2>(Action<T1, T2> action, T1 value1, T2 value2)
	{
		GClass855.Class471<T1, T2> @class = new GClass855.Class471<T1, T2>();
		@class.action = action;
		@class.value1 = value1;
		@class.value2 = value2;
		return new Action(@class.method_0);
	}

	// Token: 0x06003905 RID: 14597 RVA: 0x0019CE99 File Offset: 0x0019B099
	public static UnityAction BindToUnityAction<T>(Action<T> action, T value)
	{
		GClass855.Class472<T> @class = new GClass855.Class472<T>();
		@class.action = action;
		@class.value = value;
		return new UnityAction(@class.method_0);
	}

	// Token: 0x06003906 RID: 14598 RVA: 0x0019CEB9 File Offset: 0x0019B0B9
	public static UnityAction BindToUnityAction<T1, T2>(Action<T1, T2> action, T1 value1, T2 value2)
	{
		GClass855.Class473<T1, T2> @class = new GClass855.Class473<T1, T2>();
		@class.action = action;
		@class.value1 = value1;
		@class.value2 = value2;
		return new UnityAction(@class.method_0);
	}

	// Token: 0x06003907 RID: 14599 RVA: 0x0019CEE0 File Offset: 0x0019B0E0
	public static float Length(this Quaternion quaternion)
	{
		return Mathf.Sqrt(quaternion.x * quaternion.x + quaternion.y * quaternion.y + quaternion.z * quaternion.z + quaternion.w * quaternion.w);
	}

	// Token: 0x06003908 RID: 14600 RVA: 0x0034F63C File Offset: 0x0034D83C
	public static void Normalize(this Quaternion quaternion)
	{
		float num = quaternion.Length();
		if (Mathf.Approximately(num, 1f))
		{
			return;
		}
		if (Mathf.Approximately(num, 0f))
		{
			quaternion.Set(0f, 0f, 0f, 1f);
			return;
		}
		quaternion.Set(quaternion.x / num, quaternion.y / num, quaternion.z / num, quaternion.w / num);
	}

	// Token: 0x06003909 RID: 14601 RVA: 0x0019CF1E File Offset: 0x0019B11E
	public static Coroutine WaitOneFrame(this MonoBehaviour component, Action callback)
	{
		if (!component.isActiveAndEnabled)
		{
			return null;
		}
		return component.StartCoroutine(GClass855.Co_Wait(0f, callback));
	}

	// Token: 0x0600390A RID: 14602 RVA: 0x0019CF3B File Offset: 0x0019B13B
	public static Coroutine WaitFrames(this MonoBehaviour component, int frames, Action callback)
	{
		if (!component.isActiveAndEnabled)
		{
			return null;
		}
		return component.StartCoroutine(GClass855.smethod_3(frames, callback));
	}

	// Token: 0x0600390B RID: 14603 RVA: 0x0019CF54 File Offset: 0x0019B154
	public static Coroutine WaitSeconds(this MonoBehaviour component, float time, Action action)
	{
		if (!component.isActiveAndEnabled)
		{
			return null;
		}
		return component.StartCoroutine(GClass855.Co_Wait(time, action));
	}

	// Token: 0x0600390C RID: 14604 RVA: 0x0019CF6D File Offset: 0x0019B16D
	public static Coroutine WaitForEndOfFrame(this MonoBehaviour component, Action action)
	{
		if (!component.isActiveAndEnabled)
		{
			return null;
		}
		return component.StartCoroutine(GClass855.smethod_4(action));
	}

	// Token: 0x0600390D RID: 14605 RVA: 0x0019CF85 File Offset: 0x0019B185
	public static IEnumerator Co_Wait(float seconds, Action callback)
	{
		GClass855.Class474 @class = new GClass855.Class474(0);
		@class.seconds = seconds;
		@class.callback = callback;
		return @class;
	}

	// Token: 0x0600390E RID: 14606 RVA: 0x0019CF9B File Offset: 0x0019B19B
	public static IEnumerator smethod_3(int framesCount, [CanBeNull] Action callback)
	{
		GClass855.Class476 @class = new GClass855.Class476(0);
		@class.framesCount = framesCount;
		@class.callback = callback;
		return @class;
	}

	// Token: 0x0600390F RID: 14607 RVA: 0x0019CFB1 File Offset: 0x0019B1B1
	public static IEnumerator smethod_4([CanBeNull] Action callback)
	{
		GClass855.Class475 @class = new GClass855.Class475(0);
		@class.callback = callback;
		return @class;
	}

	// Token: 0x06003910 RID: 14608 RVA: 0x0034F6B0 File Offset: 0x0034D8B0
	public static List<WaveInfoClass> ServerOptimizeCountWaves(List<WaveInfoClass> wavesProfiles)
	{
		GClass624<WildSpawnType, BotDifficulty, GClass855.Class468> gclass = new GClass624<WildSpawnType, BotDifficulty, GClass855.Class468>();
		foreach (WaveInfoClass waveInfoClass in wavesProfiles)
		{
			int limit = waveInfoClass.Limit;
			GClass855.Class468 @class;
			if (gclass.TryGet(waveInfoClass.Role, waveInfoClass.Difficulty, out @class))
			{
				@class.Val += limit;
			}
			else
			{
				GClass855.Class468 class2 = new GClass855.Class468();
				class2.Val += limit;
				gclass.Add(waveInfoClass.Role, waveInfoClass.Difficulty, class2);
			}
		}
		IEnumerable<GClass623<WildSpawnType, BotDifficulty, GClass855.Class468>> allVals = gclass.GetAllVals();
		List<WaveInfoClass> list = new List<WaveInfoClass>();
		foreach (GClass623<WildSpawnType, BotDifficulty, GClass855.Class468> gclass2 in allVals)
		{
			list.Add(new WaveInfoClass(gclass2.Value.Val, gclass2.PrimaryKey, gclass2.SecondaryKey));
		}
		return list;
	}

	// Token: 0x06003911 RID: 14609 RVA: 0x0034F7C4 File Offset: 0x0034D9C4
	public static void DecomposeSwingTwist(this Quaternion quaternion, Vector3 twistNormal, out Quaternion swing, out Quaternion twist)
	{
		Vector3 vector = new Vector3(quaternion.x, quaternion.y, quaternion.z);
		if (vector.sqrMagnitude < Mathf.Epsilon)
		{
			Vector3 vector2 = quaternion * twistNormal;
			Vector3 axis = Vector3.Cross(twistNormal, vector2);
			if (axis.sqrMagnitude > Mathf.Epsilon)
			{
				float angle = Vector3.Angle(twistNormal, vector2);
				swing = Quaternion.AngleAxis(angle, axis);
			}
			else
			{
				swing = Quaternion.identity;
			}
			twist = Quaternion.AngleAxis(180f, twistNormal);
			return;
		}
		Vector3 vector3 = Vector3.Project(vector, twistNormal);
		twist = new Quaternion(vector3.x, vector3.y, vector3.z, quaternion.w);
		twist = Quaternion.Normalize(twist);
		swing = quaternion * Quaternion.Inverse(twist);
	}

	// Token: 0x06003912 RID: 14610 RVA: 0x0034F8A0 File Offset: 0x0034DAA0
	public static float SqrDistHorizontal(Vector3 a, Vector3 b)
	{
		float num = a.x - b.x;
		float num2 = a.z - b.z;
		return num * num + num2 * num2;
	}

	// Token: 0x06003913 RID: 14611 RVA: 0x0019CFC0 File Offset: 0x0019B1C0
	public static EHysteresisState Hysteresis(float input, float threshold, float negativeDeviation, float positiveDeviation)
	{
		if (input > threshold + positiveDeviation)
		{
			return EHysteresisState.AboveTreshold;
		}
		if (input >= threshold - negativeDeviation)
		{
			return EHysteresisState.BetweenThresholds;
		}
		return EHysteresisState.LessThanTreshold;
	}

	// Token: 0x06003914 RID: 14612 RVA: 0x0019CFD3 File Offset: 0x0019B1D3
	public static EHysteresisState Hysteresis(float input, float threshold, float deviation)
	{
		if (input > threshold + deviation)
		{
			return EHysteresisState.AboveTreshold;
		}
		if (input >= threshold - deviation)
		{
			return EHysteresisState.BetweenThresholds;
		}
		return EHysteresisState.LessThanTreshold;
	}

	// Token: 0x04002C97 RID: 11415
	public const float LOW_ACCURACY_DELTA = 0.001f;

	// Token: 0x04002C98 RID: 11416
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x04002C99 RID: 11417
	[NonSerialized]
	public static float Float_0;

	// Token: 0x04002C9A RID: 11418
	[NonSerialized]
	public static System.Random Random_0 = new System.Random();

	// Token: 0x04002C9B RID: 11419
	[NonSerialized]
	public static bool Bool_1 = true;

	// Token: 0x04002C9C RID: 11420
	[NonSerialized]
	public static double Double_0;

	// Token: 0x04002C9D RID: 11421
	public const float MAX_NAVMESH_HIT_OFFSET = 0.04f;

	// Token: 0x04002C9E RID: 11422
	[NonSerialized]
	public static Dictionary<string, Task<Sprite>> Dictionary_0 = new Dictionary<string, Task<Sprite>>();

	// Token: 0x02002419 RID: 9241
	public enum SideTurn
	{
		// Token: 0x0400D675 RID: 54901
		left,
		// Token: 0x0400D676 RID: 54902
		right
	}

	// Token: 0x0200241A RID: 9242
	public class Class468
	{
		// Token: 0x0400D677 RID: 54903
		public int Val;
	}

	// Token: 0x0200241B RID: 9243
	[CompilerGenerated]
	public class Class469<T>
	{
		// Token: 0x0601133B RID: 70459 RVA: 0x00232E97 File Offset: 0x00231097
		public void method_0()
		{
			this.action(this.value);
		}

		// Token: 0x0400D678 RID: 54904
		public Action<T> action;

		// Token: 0x0400D679 RID: 54905
		public T value;
	}

	// Token: 0x0200241C RID: 9244
	[CompilerGenerated]
	public class Class470<T, U>
	{
		// Token: 0x0601133D RID: 70461 RVA: 0x00232EB2 File Offset: 0x002310B2
		public void method_0(U value2)
		{
			this.action(this.value1, value2);
		}

		// Token: 0x0400D67A RID: 54906
		public Action<T, U> action;

		// Token: 0x0400D67B RID: 54907
		public T value1;
	}

	// Token: 0x0200241D RID: 9245
	[CompilerGenerated]
	public class Class471<T, U>
	{
		// Token: 0x0601133F RID: 70463 RVA: 0x00232ECE File Offset: 0x002310CE
		public void method_0()
		{
			this.action(this.value1, this.value2);
		}

		// Token: 0x0400D67C RID: 54908
		public Action<T, U> action;

		// Token: 0x0400D67D RID: 54909
		public T value1;

		// Token: 0x0400D67E RID: 54910
		public U value2;
	}

	// Token: 0x0200241E RID: 9246
	[CompilerGenerated]
	public class Class472<T>
	{
		// Token: 0x06011341 RID: 70465 RVA: 0x00232EEF File Offset: 0x002310EF
		public void method_0()
		{
			this.action(this.value);
		}

		// Token: 0x0400D67F RID: 54911
		public Action<T> action;

		// Token: 0x0400D680 RID: 54912
		public T value;
	}

	// Token: 0x0200241F RID: 9247
	[CompilerGenerated]
	public class Class473<T, U>
	{
		// Token: 0x06011343 RID: 70467 RVA: 0x00232F0A File Offset: 0x0023110A
		public void method_0()
		{
			this.action(this.value1, this.value2);
		}

		// Token: 0x0400D681 RID: 54913
		public Action<T, U> action;

		// Token: 0x0400D682 RID: 54914
		public T value1;

		// Token: 0x0400D683 RID: 54915
		public U value2;
	}
}
