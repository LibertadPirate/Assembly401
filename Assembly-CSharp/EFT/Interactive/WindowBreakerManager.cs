using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D25 RID: 7461
	[GAttribute8(22000)]
	public class WindowBreakerManager : MonoBehaviour
	{
		// Token: 0x17002776 RID: 10102
		// (get) Token: 0x0600E470 RID: 58480 RVA: 0x0020FE47 File Offset: 0x0020E047
		// (set) Token: 0x0600E471 RID: 58481 RVA: 0x0020FE4E File Offset: 0x0020E04E
		public static WindowBreakerManager Instance { get; set; }

		// Token: 0x0600E472 RID: 58482 RVA: 0x005A4B78 File Offset: 0x005A2D78
		public void Awake()
		{
			if (WindowBreakerManager.Instance != null)
			{
				Debug.LogError("Several WindowBreakerManager in scenes!", base.gameObject);
				UnityEngine.Object.DestroyImmediate(WindowBreakerManager.Instance);
			}
			WindowBreakerManager.Instance = this;
			WindowBreaker.OnWindowHitAction += WindowBreakerManager.smethod_0;
			this.method_0();
		}

		// Token: 0x0600E473 RID: 58483 RVA: 0x005A4BCC File Offset: 0x005A2DCC
		public void Update()
		{
			if (WindowBreakerManager.queue_0.Count == 0)
			{
				return;
			}
			WindowBreakerManager.Struct975 @struct = WindowBreakerManager.queue_0.Dequeue();
			@struct.Breakable.Break(@struct.Crack, @struct.Position, @struct.Force, @struct.Angle);
		}

		// Token: 0x0600E474 RID: 58484 RVA: 0x0020FE56 File Offset: 0x0020E056
		public void OnDestroy()
		{
			WindowBreakerManager.Instance = null;
			this.queue_1.Clear();
			WindowBreaker.OnWindowHitAction -= WindowBreakerManager.smethod_0;
		}

		// Token: 0x0600E475 RID: 58485 RVA: 0x005A4C18 File Offset: 0x005A2E18
		public void ReturnToPool(GStruct438 piece)
		{
			if (piece.Transform != null)
			{
				piece.Transform.parent = WindowBreakerManager.Instance.transform;
				piece.Transform.localScale = Vector3.one;
			}
			else
			{
				Debug.LogError("Piece.Transform is null");
			}
			if (piece.MeshRenderer != null)
			{
				piece.MeshRenderer.enabled = false;
				piece.MeshRenderer.sharedMaterial = null;
			}
			else
			{
				Debug.LogError("Piece.MeshRenderer is null");
			}
			if (piece.MeshFilter != null)
			{
				piece.MeshFilter.sharedMesh = null;
			}
			else
			{
				Debug.LogError("Piece.MeshFilter is null");
			}
			if (piece.MeshCollider != null)
			{
				piece.MeshCollider.sharedMesh = null;
			}
			else
			{
				Debug.LogError("Piece.MeshCollider is null");
			}
			this.queue_1.Enqueue(piece);
		}

		// Token: 0x0600E476 RID: 58486 RVA: 0x0020FE7A File Offset: 0x0020E07A
		public GStruct438 GetBrokenWindowPiece()
		{
			if (this.queue_1 != null && this.queue_1.Count != 0)
			{
				return this.queue_1.Dequeue();
			}
			return this.method_1();
		}

		// Token: 0x0600E477 RID: 58487 RVA: 0x005A4CF0 File Offset: 0x005A2EF0
		public static void smethod_0(WindowBreaker windowBreaker, DamageInfoStruct info, WindowBreakingConfig.Crack brokenWindowCrack, float angle)
		{
			WindowBreakerManager.queue_0.Enqueue(new WindowBreakerManager.Struct975
			{
				Breakable = windowBreaker,
				Crack = brokenWindowCrack,
				Position = info.HitPoint,
				Force = info.Direction.normalized,
				Angle = angle
			});
		}

		// Token: 0x0600E478 RID: 58488 RVA: 0x005A4D48 File Offset: 0x005A2F48
		public void method_0()
		{
			this.queue_1 = new Queue<GStruct438>();
			for (int i = 0; i < 5000; i++)
			{
				this.queue_1.Enqueue(this.method_1());
			}
		}

		// Token: 0x0600E479 RID: 58489 RVA: 0x0020FEA3 File Offset: 0x0020E0A3
		public GStruct438 method_1()
		{
			return UnityEngine.Object.Instantiate<BrokenWindowPieceTemplate>(this._stuckPiecePrefab, base.transform).GetPiece();
		}

		// Token: 0x0600E47A RID: 58490 RVA: 0x005A4D84 File Offset: 0x005A2F84
		public static GStruct438 CreateBrokenWindowPiece()
		{
			GameObject gameObject = new GameObject();
			gameObject.SetActive(false);
			gameObject.transform.localScale = Vector3.one;
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.enabled = false;
			MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
			meshCollider.convex = true;
			BallisticCollider ballisticCollider = gameObject.AddComponent<BallisticCollider>();
			GameObject gameObject2 = new GameObject();
			gameObject2.layer = LayerMask.NameToLayer("Triggers");
			gameObject2.transform.SetParent(gameObject.transform);
			BoxCollider boxCollider = gameObject2.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			BrokenWindowPieceCollider brokenWindowPieceCollider = gameObject2.AddComponent<BrokenWindowPieceCollider>();
			boxCollider.enabled = false;
			brokenWindowPieceCollider.Collider = boxCollider;
			return new GStruct438
			{
				GameObject = gameObject,
				Transform = gameObject.transform,
				MeshFilter = meshFilter,
				MeshRenderer = meshRenderer,
				MeshCollider = meshCollider,
				BallisticCollider = ballisticCollider,
				ChildTransform = gameObject2.transform,
				ChildBoxCollider = boxCollider,
				ChildFragileCollider = brokenWindowPieceCollider
			};
		}

		// Token: 0x0400ACA2 RID: 44194
		private const int int_0 = 5000;

		// Token: 0x0400ACA3 RID: 44195
		[CompilerGenerated]
		private static WindowBreakerManager windowBreakerManager_0;

		// Token: 0x0400ACA4 RID: 44196
		private static readonly Queue<WindowBreakerManager.Struct975> queue_0 = new Queue<WindowBreakerManager.Struct975>();

		// Token: 0x0400ACA5 RID: 44197
		[SerializeField]
		private BrokenWindowPieceTemplate _stuckPiecePrefab;

		// Token: 0x0400ACA6 RID: 44198
		private Queue<GStruct438> queue_1 = new Queue<GStruct438>();

		// Token: 0x02003390 RID: 13200
		public interface GInterface469
		{
			// Token: 0x060148AE RID: 84142
			void Break(WindowBreakingConfig.Crack crack, in Vector3 position, in Vector3 force, float angle);
		}

		// Token: 0x02003391 RID: 13201
		public struct Struct975
		{
			// Token: 0x04011348 RID: 70472
			public WindowBreakerManager.GInterface469 Breakable;

			// Token: 0x04011349 RID: 70473
			public WindowBreakingConfig.Crack Crack;

			// Token: 0x0401134A RID: 70474
			public Vector3 Position;

			// Token: 0x0401134B RID: 70475
			public Vector3 Force;

			// Token: 0x0401134C RID: 70476
			public float Angle;
		}
	}
}
