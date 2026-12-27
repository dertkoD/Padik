using System;
using System.Collections.Generic;
using UnityEngine;

namespace Padik.Rendering
{
    [DisallowMultipleComponent]
    public sealed class PickupOutlineTarget : MonoBehaviour
    {
        public enum Kind { Weapon, Health }

        [Serializable]
        internal struct Surface
        {
            [SerializeField] private Renderer renderer;
            [SerializeField, Min(1)] private int subMeshCount;

            public Renderer Renderer => renderer;
            public int SubMeshCount => subMeshCount;
        }

        [SerializeField] private Kind kind;
        [SerializeField, Tooltip("Renderers of the ground model only, including all of its submeshes.")]
        private Surface[] surfaces;

        internal static readonly HashSet<PickupOutlineTarget> Active = new();

        internal Kind OutlineKind => kind;
        internal Surface[] Surfaces => surfaces;

        private void OnEnable() => Active.Add(this);
        private void OnDisable() => Active.Remove(this);
    }
}
