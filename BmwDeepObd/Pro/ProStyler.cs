using System.Collections.Generic;
using Android.App;
using Android.Views;
using Android.Widget;

namespace BmwDeepObd.Pro
{
    /// <summary>
    /// Restyles existing settings screens at runtime, so the original layout files stay unchanged:
    /// every caption becomes a small section label and the controls below it are moved into a card.
    /// </summary>
    public static class ProStyler
    {
        public static void ApplyCardSections(Activity activity, LinearLayout root)
        {
            if (activity == null || root == null)
            {
                return;
            }

            List<View> children = new List<View>();
            for (int i = 0; i < root.ChildCount; i++)
            {
                children.Add(root.GetChildAt(i));
            }

            root.RemoveAllViews();
            int sidePadding = ProCommon.Dp(activity, 16);
            root.SetPadding(sidePadding, 0, sidePadding, ProCommon.Dp(activity, 24));

            List<LinearLayout> cards = new List<LinearLayout>();
            LinearLayout card = null;
            foreach (View child in children)
            {
                if (IsCaption(child))
                {
                    StyleCaption(activity, child as TextView);
                    root.AddView(child);
                    card = null;
                    continue;
                }

                if (card == null)
                {
                    card = new LinearLayout(activity) { Orientation = Orientation.Vertical };
                    card.SetBackgroundResource(Resource.Drawable.pro_card_bg);
                    int padH = ProCommon.Dp(activity, 12);
                    int padV = ProCommon.Dp(activity, 6);
                    card.SetPadding(padH, padV, padH, padV);
                    LinearLayout.LayoutParams cardParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
                    cardParams.TopMargin = ProCommon.Dp(activity, 6);
                    card.LayoutParameters = cardParams;
                    root.AddView(card);
                    cards.Add(card);
                }

                if (child is Button button && !(child is CompoundButton))
                {
                    StyleButton(activity, button);
                }

                card.AddView(child);
            }

            // hide cards whose controls are all hidden by the activity
            root.ViewTreeObserver.GlobalLayout += (sender, args) =>
            {
                foreach (LinearLayout cardView in cards)
                {
                    bool anyVisible = false;
                    for (int i = 0; i < cardView.ChildCount; i++)
                    {
                        if (cardView.GetChildAt(i).Visibility == ViewStates.Visible)
                        {
                            anyVisible = true;
                            break;
                        }
                    }

                    ViewStates state = anyVisible ? ViewStates.Visible : ViewStates.Gone;
                    if (cardView.Visibility != state)
                    {
                        cardView.Visibility = state;
                    }
                }
            };
        }

        private static bool IsCaption(View view)
        {
            if (!(view is TextView) || view is Button || view is EditText)
            {
                return false;
            }

            if (view.Id == View.NoId)
            {
                return false;
            }

            try
            {
                string name = view.Resources?.GetResourceEntryName(view.Id);
                return name != null && name.Contains("Caption");
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        private static void StyleCaption(Activity activity, TextView caption)
        {
            if (caption == null)
            {
                return;
            }

            caption.SetBackgroundColor(Android.Graphics.Color.Transparent);
            caption.SetTextColor(ProCommon.GetColor(activity, Resource.Color.pro_muted));
            caption.SetAllCaps(true);
            caption.LetterSpacing = 0.08f;
            caption.TextSize = 11;
            caption.SetPadding(ProCommon.Dp(activity, 4), ProCommon.Dp(activity, 20), ProCommon.Dp(activity, 4), ProCommon.Dp(activity, 4));
        }

        private static void StyleButton(Activity activity, Button button)
        {
            button.SetBackgroundResource(Resource.Drawable.pro_button_outline_bg);
            button.SetTextColor(ProCommon.GetColor(activity, Resource.Color.pro_text));
            button.SetAllCaps(false);
            if (button.LayoutParameters is ViewGroup.MarginLayoutParams marginParams)
            {
                marginParams.TopMargin = ProCommon.Dp(activity, 6);
                marginParams.BottomMargin = ProCommon.Dp(activity, 6);
            }
        }
    }
}
