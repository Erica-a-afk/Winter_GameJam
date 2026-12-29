using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PAP.EditorTools
{
    /// <summary>
    /// TurtleAnimation.fbx의 거북이를 게임에 맞춘다. 재질마다 다른 색은 정점 색으로 구워 다른 모델과 같은 셰이더로 그리고,
    /// 동작은 원본을 두고 복사본을 손본다: 스스로 나아가는 움직임을 빼고, 걸음을 키우고, 빠르기를 맞춘다.
    /// </summary>
    public static class TurtleRig
    {
        private const string Source = BuildKit.Root + "/TurtleAnimation.fbx";
        private const string BodyPath = "Armature/Root/Body";
        private const float Size = 0.45f;
        // 원본은 발바닥이 원점보다 이만큼 위에 있다
        private const float FootGap = 0.045f;
        // 걷는 속도에 비해 보폭이 짧아 미끄러져 보이지 않게 발의 움직임을 키운다
        private const float StrideScale = 1.45f;
        private const float ShellTop = 0.7f;

        /// <summary>parent 밑에 뼈대를 놓고 body에 잇는다. 항아리를 이는 자리를 돌려준다.</summary>
        public static Transform Create(Transform parent, TurtleBody body)
        {
            var rig = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Source), parent);
            rig.name = "Rig";
            rig.transform.localScale = Vector3.one * Size;
            rig.transform.localPosition = Vector3.down * FootGap;
            var skin = rig.GetComponentInChildren<SkinnedMeshRenderer>();
            skin.sharedMesh = BakeColors(skin.sharedMesh, skin.sharedMaterials);
            skin.updateWhenOffscreen = true;

            var animator = rig.AddComponent<Animator>();
            animator.runtimeAnimatorController = CreateController(rig.transform);
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            Transform bone = rig.transform.Find(BodyPath);
            Transform hold = BuildKit.Child(parent, "HoldPoint", new Vector3(0f, ShellTop, -0.05f));
            BuildKit.SetFields(body, ("animator", animator), ("bodyBone", bone), ("head", bone.Find("Head")), ("holdPoint", hold));
            BuildKit.SetArray(body, "legs", new[] { "Front.L", "Front.R", "Back.L", "Back.R" }.Select(name => (Object)bone.Find(name)).ToList());
            BuildKit.SetChoice(body, "ground", ~(1 << BuildKit.TurtleLayer | 1 << BuildKit.WallLayer));
            return hold;
        }

        private static Mesh BakeColors(Mesh source, Material[] materials)
        {
            var colors = new Color[source.vertexCount];
            var triangles = new List<int>();
            for (int i = 0; i < source.subMeshCount; i++)
            {
                Color color = materials[i].GetColor("_BaseColor");
                color.a = 0f; // 알파는 발광 세기
                foreach (int index in source.GetTriangles(i)) colors[index] = color;
                triangles.AddRange(source.GetTriangles(i));
            }

            string path = BuildKit.Root + "/Meshes/Turtle_Skin.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool isNew = mesh == null;
            if (isNew) mesh = new Mesh();
            mesh.Clear();
            mesh.name = "Turtle_Skin";
            mesh.vertices = source.vertices;
            mesh.normals = source.normals;
            mesh.colors = colors;
            mesh.uv = new Vector2[source.vertexCount];
            mesh.boneWeights = source.boneWeights;
            mesh.bindposes = source.bindposes;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateBounds();
            if (isNew) AssetDatabase.CreateAsset(mesh, path);
            EditorUtility.SetDirty(mesh);
            return mesh;
        }

        private static AnimatorController CreateController(Transform rig)
        {
            string path = BuildKit.Root + "/Animations/Turtle.controller";
            AssetDatabase.DeleteAsset(path);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Pace", AnimatorControllerParameterType.Float);
            controller.AddParameter("Swim", AnimatorControllerParameterType.Bool);
            AnimatorStateMachine machine = controller.layers[0].stateMachine;

            // 느리게 걸으면 숨쉬기와 걷기가 섞인다. 걷기 빠르기는 실제 속도를 따른다
            AnimatorState idle = machine.AddState("Idle"), walk = machine.AddState("Walk"), swim = machine.AddState("Swim");
            idle.motion = Clip("Idle_Breathe", "Idle", true);
            walk.motion = Clip("Walk_Tippy_InPlace", "Walk", true, StrideScale);
            walk.speedParameterActive = true;
            walk.speedParameter = "Pace";
            swim.motion = Clip("Swim_Paddle", "Swim", true, 1.3f);
            swim.speed = 0.9f;
            machine.defaultState = idle;
            Link(idle, walk, "Speed", AnimatorConditionMode.Greater, 0.08f, 0.12f);
            Link(walk, idle, "Speed", AnimatorConditionMode.Less, 0.06f, 0.15f);
            foreach (AnimatorState state in new[] { idle, walk }) Link(state, swim, "Swim", AnimatorConditionMode.If, 0f, 0.2f);
            Link(swim, idle, "Swim", AnimatorConditionMode.IfNot, 0f, 0.2f);

            // 한 번 하고 끝나는 동작. 스크립트가 이름으로 튼다. 걷기는 밑에서 계속 돌고, 동작은 몸통과 다리로 나눠 그 위에 얹는다.
            // 걷는 동안에는 다리 층의 힘을 빼서 발은 걷고 몸만 동작을 한다
            AnimatorStateMachine[] layers = { AddLayer("Action", false), AddLayer("ActionLegs", true) };
            Action("Grab", Clip("Grab_Chop_Stow", "Grab", false), 1.9f, 0.85f);
            Action("Throw", Clip("Throw_ShellPop", "Throw", false), 1.4f, 0.85f);
            Action("Dive", Clip("Dive", "Dive", false), 1.7f, 1f);
            Action("Shake", Clip("Exit_WaterShake", "Shake", false, 1f, 0.45f), 1.5f, 0.9f);
            return controller;

            void Action(string name, AnimationClip clip, float speed, float exit)
            {
                foreach (AnimatorStateMachine layer in layers)
                {
                    AnimatorState state = layer.AddState(name);
                    state.motion = clip;
                    state.speed = speed;
                    AnimatorStateTransition done = state.AddTransition(layer.defaultState);
                    done.hasExitTime = true;
                    done.exitTime = exit;
                    done.hasFixedDuration = true;
                    done.duration = 0.12f;
                }
            }

            AnimatorStateMachine AddLayer(string name, bool isLegs)
            {
                var mask = new AvatarMask { name = name + "Mask" };
                // 뼈 경로는 Animator가 붙은 자리에서부터 적어야 한다
                string[] paths = rig.GetComponentsInChildren<Transform>().Select(bone => AnimationUtility.CalculateTransformPath(bone, rig)).ToArray();
                mask.transformCount = paths.Length;
                for (int i = 0; i < paths.Length; i++)
                {
                    mask.SetTransformPath(i, paths[i]);
                    mask.SetTransformActive(i, IsLeg(paths[i]) == isLegs);
                }

                var states = new AnimatorStateMachine { name = name, hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(mask, controller);
                AssetDatabase.AddObjectToAsset(states, controller);
                // 아무 동작도 없는 상태에서는 밑의 걷기가 그대로 보인다
                states.defaultState = states.AddState("None");
                controller.AddLayer(new AnimatorControllerLayer { name = name, stateMachine = states, avatarMask = mask, defaultWeight = 1f, blendingMode = AnimatorLayerBlendingMode.Override });
                return states;
            }
        }

        private static bool IsLeg(string path) => path.Contains("Front.") || path.Contains("Back.");

        private static void Link(AnimatorState from, AnimatorState to, string parameter, AnimatorConditionMode mode, float threshold, float duration)
        {
            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = duration;
            transition.AddCondition(mode, threshold, parameter);
        }

        // 원본 동작을 복사해 손본다. legScale은 발이 움직이는 폭, start는 앞부분을 잘라 낼 시간(초)
        private static AnimationClip Clip(string source, string name, bool isLooping, float legScale = 1f, float start = 0f)
        {
            var original = AssetDatabase.LoadAllAssetsAtPath(Source).OfType<AnimationClip>().First(clip => clip.name == "Armature|" + source);
            string path = $"{BuildKit.Root}/Animations/Turtle_{name}.anim";
            var copy = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            bool isNew = copy == null;
            if (isNew) copy = new AnimationClip();
            copy.ClearCurves();
            copy.frameRate = original.frameRate;
            foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(original))
            {
                bool isPosition = binding.propertyName.StartsWith("m_LocalPosition"), isLeg = IsLeg(binding.path);
                AnimationCurve curve = AnimationUtility.GetEditorCurve(original, binding);
                // 실제로 나아가는 것은 스크립트의 몫이라 뼈대는 제자리에 둔다
                if (isPosition && binding.path == "Armature/Root") curve = AnimationCurve.Constant(0f, original.length, 0f);
                if (isPosition && binding.path == BodyPath && binding.propertyName.EndsWith("z")) curve = AnimationCurve.Constant(0f, original.length, 0f);
                // 잠수할 때 가라앉는 것도 스크립트가 한다
                if (isPosition && binding.path == BodyPath && binding.propertyName.EndsWith("y") && name == "Dive") curve = AnimationCurve.Constant(0f, original.length, curve.Evaluate(0f));
                if (isPosition && isLeg && legScale != 1f && !binding.propertyName.EndsWith("x")) curve = Widen(curve, legScale);
                if (start > 0f) curve = CutStart(curve, start, original.length);
                AnimationUtility.SetEditorCurve(copy, binding, curve);
            }

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(copy);
            settings.loopTime = isLooping;
            AnimationUtility.SetAnimationClipSettings(copy, settings);
            if (isNew) AssetDatabase.CreateAsset(copy, path);
            EditorUtility.SetDirty(copy);
            return copy;
        }

        // 가운데 값을 두고 오르내리는 폭만 키운다.
        private static AnimationCurve Widen(AnimationCurve curve, float scale)
        {
            Keyframe[] keys = curve.keys;
            float low = keys.Min(key => key.value), high = keys.Max(key => key.value), middle = (low + high) * 0.5f;
            for (int i = 0; i < keys.Length; i++)
            {
                keys[i].value = middle + (keys[i].value - middle) * scale;
                keys[i].inTangent *= scale;
                keys[i].outTangent *= scale;
            }

            return new AnimationCurve(keys);
        }

        private static AnimationCurve CutStart(AnimationCurve curve, float start, float end)
        {
            var keys = new List<Keyframe>();
            const float step = 1f / 24f;
            for (float t = start; t < end + step * 0.5f; t += step) keys.Add(new Keyframe(t - start, curve.Evaluate(t)));
            var cut = new AnimationCurve(keys.ToArray());
            for (int i = 0; i < keys.Count; i++) cut.SmoothTangents(i, 0f);
            return cut;
        }
    }
}
