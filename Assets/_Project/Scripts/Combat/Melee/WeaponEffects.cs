using System.Collections.Generic;
using UnityEngine;

namespace Padik.Combat
{
    internal sealed class WeaponEffects
    {
        private readonly Animator screen;
        private readonly Animator firstSpark;

        private readonly Camera eye;
        private readonly AudioSource sound;

        private readonly List<Animator> sparks = new();
        private readonly List<Vector3> contacts = new();

        public WeaponEffects(
            Animator screen,
            Animator firstSpark,
            Camera eye,
            AudioSource sound)
        {
            this.screen = screen;
            this.firstSpark = firstSpark;
            this.eye = eye;
            this.sound = sound;

            if (firstSpark != null)
                sparks.Add(firstSpark);
        }

        public void Clear()
        {
            contacts.Clear();
        }

        public void Impact(MeleeAttack attack, float volume)
        {
            if (sound != null && attack.sound != null)
                sound.PlayOneShot(attack.sound, volume);

            if (screen != null &&
                !string.IsNullOrEmpty(attack.effect))
            {
                screen.Play(attack.effect, 0, 0f);
            }
        }

        public void ShowContact(
            int index,
            Vector3 world,
            string effect)
        {
            if (firstSpark == null ||
                string.IsNullOrEmpty(effect))
                return;

            if (index == sparks.Count)
            {
                Animator newSpark = Object.Instantiate(
                    firstSpark,
                    firstSpark.transform.parent,
                    false);

                sparks.Add(newSpark);
            }

            contacts.Add(world);

            sparks[index].Play(effect, 0, 0f);
        }

        public void ProjectContacts()
        {
            for (int i = 0; i < contacts.Count; i++)
            {
                Vector3 point = eye.WorldToViewportPoint(
                    contacts[i]);

                RectTransform rect =
                    (RectTransform)sparks[i].transform;

                Vector2 size =
                    ((RectTransform)rect.parent).rect.size;

                rect.anchoredPosition = point.z > 0f
                    ? Vector2.Scale(
                        size,
                        new Vector2(
                            point.x - 239f / 480f,
                            point.y - 165f / 270f))
                    : size * 2f;
            }
        }

        public void SetSpeed(float speed)
        {
            if (screen != null)
                screen.speed = speed;

            foreach (Animator spark in sparks)
                spark.speed = speed;
        }
    }
}