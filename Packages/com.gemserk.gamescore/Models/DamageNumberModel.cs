using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Models
{
    public class DamageNumberModel : MonoBehaviour
    {
        private static readonly int Enter = Animator.StringToHash("Enter");
        
        public Text text;
        
        public Animator animator;
        public RectTransform targetTransform;

        public Vector3 defaultOffset = new Vector3(0, 2.5f, 0f);
        public Vector3 randomOffset = new Vector3(0, 0, 0f);

        public string numberFormat = "{0:0}";
        
        private Action<object> callback;

        public void Play(Vector3 position, float total, Action<object> numberCallback)
        {
            callback = numberCallback;

            var positionOffset = new Vector3(
                UnityEngine.Random.Range(-randomOffset.x, randomOffset.x), 
                UnityEngine.Random.Range(-randomOffset.y, randomOffset.y), 
                0);
            
            // text.text = $"{total:0}";
            text.text = string.Format(CultureInfo.InvariantCulture, numberFormat, total);

            if (animator)
            {
                transform.position = position + defaultOffset + positionOffset;
                animator.SetTrigger(Enter);
            }
            else
            {
                transform.position = position + defaultOffset + positionOffset;

                var tween = LeanTween.moveLocalY(targetTransform.gameObject, 1f, 0.35f)
                    .setFrom(0f)
                    .setEaseOutQuad();

                // transform.localScale = new Vector3(2f, 2f, 2f);
                
                LeanTween.scale(targetTransform, new Vector3(1f, 1f, 1f), 2f / 60f)
                    .setFrom(new Vector3(2f, 2f, 2f))
                    .setEaseLinear();

                if (callback != null)
                {
                    tween.setOnCompleteParam(gameObject);
                    tween.setOnComplete(numberCallback);
                }
            }
        }

        public void OnAnimationComplete()
        {
            callback?.Invoke(gameObject);
        }
    }
}