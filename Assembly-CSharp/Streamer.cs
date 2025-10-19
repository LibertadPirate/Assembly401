using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000960 RID: 2400
public class Streamer : MonoBehaviour
{
	// Token: 0x06004E18 RID: 19992 RVA: 0x003B72E4 File Offset: 0x003B54E4
	public void Awake()
	{
		foreach (Streamer.Scene scene in this.Scenes)
		{
			scene.Distances = new Vector2(1f - this.Backlash, 1f + this.Backlash) * scene.Distance;
			scene.State = Streamer.LoadingState.NotLoaded;
			scene.LODsInstances = new GameObject[scene.LODs.Length];
			for (int j = 0; j < scene.LODs.Length; j++)
			{
				scene.LODsInstances[j] = UnityEngine.Object.Instantiate<GameObject>(scene.LODs[j]);
				scene.LODsInstances[j].transform.SetParent(base.transform, true);
				scene.LODsInstances[j].SetActive(true);
			}
		}
	}

	// Token: 0x06004E19 RID: 19993 RVA: 0x003B73A8 File Offset: 0x003B55A8
	public void Update()
	{
		CameraClass.Instance.SetCamera(Camera.main);
		if (CameraClass.Instance.Camera != null)
		{
			Vector3 position = CameraClass.Instance.Camera.transform.position;
			foreach (Streamer.Scene scene in this.Scenes)
			{
				if (scene.State != Streamer.LoadingState.Loading)
				{
					Bounds bounds = scene.Bounds;
					float val = Math.Abs(bounds.center.x - position.x) - bounds.extents.x;
					float val2 = Math.Abs(bounds.center.z - position.z) - bounds.extents.z;
					float num = Math.Max(val, 0f) + Math.Max(val2, 0f);
					if (scene.State == Streamer.LoadingState.Loaded)
					{
						if (num > scene.Distances.y)
						{
							base.StartCoroutine(this.method_0(scene));
						}
					}
					else if (num < scene.Distances.x)
					{
						this.method_1(scene);
					}
				}
			}
		}
		if (this.queue_0.Count > 0 && !this.bool_0)
		{
			Streamer.Scene scene2 = this.queue_0.Dequeue();
			base.StartCoroutine(this.method_2(scene2));
		}
	}

	// Token: 0x06004E1A RID: 19994 RVA: 0x001AC10C File Offset: 0x001AA30C
	public IEnumerator method_0(Streamer.Scene scene)
	{
		Streamer.Class699 @class = new Streamer.Class699(0);
		@class.streamer_0 = this;
		@class.scene = scene;
		return @class;
	}

	// Token: 0x06004E1B RID: 19995 RVA: 0x001AC122 File Offset: 0x001AA322
	public void method_1(Streamer.Scene scene)
	{
		Debug.Log("Start Load Scene:\n" + scene.Name);
		if (scene.State != Streamer.LoadingState.NotLoaded)
		{
			return;
		}
		this.queue_0.Enqueue(scene);
		scene.State = Streamer.LoadingState.Loading;
	}

	// Token: 0x06004E1C RID: 19996 RVA: 0x001AC156 File Offset: 0x001AA356
	public IEnumerator method_2(Streamer.Scene scene)
	{
		Streamer.Class698 @class = new Streamer.Class698(0);
		@class.streamer_0 = this;
		@class.scene = scene;
		return @class;
	}

	// Token: 0x06004E1D RID: 19997 RVA: 0x001AC16C File Offset: 0x001AA36C
	public IEnumerator method_3(Streamer.Chunk chunk)
	{
		AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(chunk.Name, LoadSceneMode.Additive);
		asyncOperation.priority = 0;
		asyncOperation.allowSceneActivation = false;
		while (asyncOperation.progress < 0.9f)
		{
			yield return null;
		}
		yield return null;
		asyncOperation.allowSceneActivation = true;
		yield return asyncOperation;
		Debug.Log("Chunk Loaded:\n" + chunk.Name);
		yield break;
	}

	// Token: 0x0400450E RID: 17678
	public Transform Player;

	// Token: 0x0400450F RID: 17679
	[Range(0f, 0.5f)]
	public float Backlash = 0.3f;

	// Token: 0x04004510 RID: 17680
	public int MaxPerformanceRaiting = 8000;

	// Token: 0x04004511 RID: 17681
	public Streamer.Scene[] Scenes;

	// Token: 0x04004512 RID: 17682
	private readonly Queue<Streamer.Scene> queue_0 = new Queue<Streamer.Scene>();

	// Token: 0x04004513 RID: 17683
	private readonly HashSet<Streamer.Scene> hashSet_0 = new HashSet<Streamer.Scene>();

	// Token: 0x04004514 RID: 17684
	private bool bool_0;

	// Token: 0x020025DB RID: 9691
	[Serializable]
	public class Scene
	{
		// Token: 0x17002DCF RID: 11727
		// (get) Token: 0x06011821 RID: 71713 RVA: 0x00236347 File Offset: 0x00234547
		// (set) Token: 0x06011822 RID: 71714 RVA: 0x0023634F File Offset: 0x0023454F
		public Vector2 Distances { get; set; }

		// Token: 0x06011823 RID: 71715 RVA: 0x00236358 File Offset: 0x00234558
		public Scene()
		{
		}

		// Token: 0x06011824 RID: 71716 RVA: 0x006656F4 File Offset: 0x006638F4
		public Scene(UnityEngine.SceneManagement.Scene scene, Bounds bounds, float distance)
		{
			this.Name = scene.name;
			this.Path = scene.path;
			this.Bounds = bounds;
			this.Distance = distance;
		}

		// Token: 0x0400DE53 RID: 56915
		public string Name;

		// Token: 0x0400DE54 RID: 56916
		public string Path;

		// Token: 0x0400DE55 RID: 56917
		public Streamer.Chunk[] Chunks;

		// Token: 0x0400DE56 RID: 56918
		public const float DefaultDistance = 150f;

		// Token: 0x0400DE57 RID: 56919
		public float Distance = 150f;

		// Token: 0x0400DE58 RID: 56920
		public GameObject[] LODs;

		// Token: 0x0400DE59 RID: 56921
		[HideInInspector]
		public Bounds Bounds;

		// Token: 0x0400DE5A RID: 56922
		[HideInInspector]
		public Streamer.LoadingState State = Streamer.LoadingState.NotLoaded;

		// Token: 0x0400DE5B RID: 56923
		[HideInInspector]
		public GameObject[] LODsInstances;
	}

	// Token: 0x020025DC RID: 9692
	[Serializable]
	public class Chunk
	{
		// Token: 0x06011825 RID: 71717 RVA: 0x00236372 File Offset: 0x00234572
		public Chunk()
		{
		}

		// Token: 0x06011826 RID: 71718 RVA: 0x0023637A File Offset: 0x0023457A
		public Chunk(UnityEngine.SceneManagement.Scene scene)
		{
			this.Name = scene.name;
			this.Path = scene.path;
		}

		// Token: 0x0400DE5D RID: 56925
		public string Name;

		// Token: 0x0400DE5E RID: 56926
		public string Path;

		// Token: 0x0400DE5F RID: 56927
		[HideInInspector]
		public Streamer.LoadingState State;
	}

	// Token: 0x020025DD RID: 9693
	public enum LoadingState
	{
		// Token: 0x0400DE61 RID: 56929
		Loading,
		// Token: 0x0400DE62 RID: 56930
		Loaded,
		// Token: 0x0400DE63 RID: 56931
		NotLoaded
	}

	// Token: 0x020025DE RID: 9694
	[CompilerGenerated]
	[Serializable]
	public class Class696
	{
		// Token: 0x06011829 RID: 71721 RVA: 0x002363B0 File Offset: 0x002345B0
		public AsyncOperation method_0(Streamer.Chunk chunk)
		{
			return SceneManager.UnloadSceneAsync(chunk.Name);
		}

		// Token: 0x0601182A RID: 71722 RVA: 0x002363BD File Offset: 0x002345BD
		public bool method_1(AsyncOperation operation)
		{
			return !operation.isDone;
		}

		// Token: 0x0400DE64 RID: 56932
		public static readonly Streamer.Class696 class696_0 = new Streamer.Class696();

		// Token: 0x0400DE65 RID: 56933
		public static Func<Streamer.Chunk, AsyncOperation> func_0;

		// Token: 0x0400DE66 RID: 56934
		public static Func<AsyncOperation, bool> func_1;
	}
}
