using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace BeanGuard
{
    public sealed class BattleDemo : MonoBehaviour
    {
        public GameObject Model;
        [Tooltip("Optional weapon prefab with its origin at the grip and the blade pointing up.")]
        public GameObject WeaponOverride;
        public AnimationClip[] Clips;
        public Camera View;
        public Renderer Ground;

        private Battle battle;
        private PlayableGraph graph;
        private Transform[] actors;
        private AnimationPlayableOutput[] outputs;
        private AnimationClipPlayable[,] animations;
        private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        private Material originalGround;
        private float elapsed;

        private void Start()
        {
            originalGround = Ground.sharedMaterial;
            Ground.sharedMaterial = Tint("Grass", new Color(.46f, .6f, .37f));
            battle = Battle.Demo();
            int count = battle.Fighters.Length;
            actors = new Transform[count];
            outputs = new AnimationPlayableOutput[count];
            animations = new AnimationClipPlayable[count, Clips.Length];
            graph = PlayableGraph.Create("Bean Guard");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            for (int i = 0; i < count; i++)
            {
                actors[i] = new GameObject("Fighter " + i).transform;
                actors[i].SetParent(transform, false);
                var model = Instantiate(Model, actors[i], false);
                // Use the FBX's forward marker instead of assuming an importer axis conversion.
                var nodes = model.GetComponentsInChildren<Transform>();
                var forward = nodes.First(t => t.name == "Forward");
                var direction = Vector3.ProjectOnPlane(forward.position - model.transform.position, Vector3.up);
                model.transform.rotation = Quaternion.Inverse(Quaternion.LookRotation(direction)) * model.transform.rotation;
                if (WeaponOverride != null)
                {
                    nodes.First(t => t.name == "ShortSword").gameObject.SetActive(false);
                    var socket = nodes.First(t => t.name == "Weapon.R");
                    Instantiate(WeaponOverride, socket, false);
                }
                foreach (var part in model.GetComponentsInChildren<Renderer>())
                {
                    if (part is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;
                    part.sharedMaterials = part.sharedMaterials.Select(m =>
                        battle.Fighters[i].Team == 1 && m.name == "Tangerine"
                            ? Tint("Blue", new Color(.22f, .6f, .83f))
                            : Tint(m.name, m.color)).ToArray();
                }

                var animator = model.GetComponent<Animator>();
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                outputs[i] = AnimationPlayableOutput.Create(graph, model.name, animator);
                for (int j = 0; j < Clips.Length; j++)
                    animations[i, j] = AnimationClipPlayable.Create(graph, Clips[j]);
            }
            graph.Play();
            Display();
        }

        // Reuse the current pipeline's default material for both Built-in and URP projects.
        private Material Tint(string key, Color color)
        {
            if (!materials.TryGetValue(key, out var material))
            {
                material = new Material(originalGround) { color = color };
                materials.Add(key, material);
            }
            return material;
        }

        private void Update()
        {
            elapsed += Time.deltaTime * Battle.Fps;
            while (elapsed >= 1)
            {
                battle.Tick();
                elapsed--;
            }
            Display();
        }

        private void Display()
        {
            View.orthographicSize = Mathf.Max(2.55f, 4.15f / View.aspect);
            for (int i = 0; i < actors.Length; i++)
            {
                var unit = battle.Fighters[i];
                actors[i].SetPositionAndRotation(new Vector3(unit.Position.X, 0, unit.Position.Y),
                    Quaternion.LookRotation(new Vector3(unit.Facing.X, 0, unit.Facing.Y)));
                int index = (int)unit.Motion;
                var clip = animations[i, index];
                float time = (unit.Frame + elapsed) / Battle.Fps;
                float length = Clips[index].length;
                bool loop = unit.Motion == Motion.Idle || unit.Motion == Motion.Run;
                clip.SetTime(loop ? time % length : Mathf.Min(time, length));
                outputs[i].SetSourcePlayable(clip);
            }
            graph.Evaluate(0);
        }

        private void OnGUI()
        {
            if (battle == null) return;
            var previous = GUI.color;
            for (int i = 0; i < actors.Length; i++)
            {
                var unit = battle.Fighters[i];
                if (unit.Health <= 0) continue;
                var point = View.WorldToScreenPoint(actors[i].position + Vector3.up * 1.98f);
                float width = Screen.height * .48f / View.orthographicSize;
                var rect = new Rect(point.x - width / 2, Screen.height - point.y, width, 8);
                GUI.color = Color.black;
                GUI.DrawTexture(rect, Texture2D.whiteTexture);
                GUI.color = unit.Team == 0 ? Color.green : Color.red;
                GUI.DrawTexture(new Rect(rect.x + 1, rect.y + 1, (width - 2) * unit.Health / unit.MaxHealth, 6),
                    Texture2D.whiteTexture);
            }
            GUI.color = previous;
            if (GUI.Button(new Rect(16, 16, 96, 36), "Restart"))
            {
                battle = Battle.Demo();
                elapsed = 0;
            }
        }

        private void OnDestroy()
        {
            if (graph.IsValid()) graph.Destroy();
            if (Ground != null && originalGround != null) Ground.sharedMaterial = originalGround;
            foreach (var material in materials.Values) Destroy(material);
        }
    }
}
