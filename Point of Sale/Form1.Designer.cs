using System.Windows.Forms;

namespace Point_of_Sale
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));

            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;


            this.txtUserID = new SiticoneNetFrameworkUI.SiticoneTextBoxAdvanced();
            this.siticoneImageButton1 = new SiticoneNetFrameworkUI.SiticoneImageButton();
            this.btnLogin = new SiticoneNetFrameworkUI.SiticoneButtonAdvanced();
            this.txtPassword = new SiticoneNetFrameworkUI.SiticoneTextBoxAdvanced();
            this.siticoneAdvancedPanel1 = new SiticoneNetFrameworkUI.SiticoneAdvancedPanel();
            this.siticoneLabel1 = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.siticoneAdvancedPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtUserID
            // 
            this.txtUserID.BackColor = System.Drawing.Color.Transparent;
            this.txtUserID.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.txtUserID.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtUserID.BottomLeftCornerRadius = 26;
            this.txtUserID.BottomRightCornerRadius = 26;
            this.txtUserID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserID.FocusBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.txtUserID.FocusImage = null;
            this.txtUserID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(48)))), ((int)(((byte)(163)))));
            this.txtUserID.HoverBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(140)))), ((int)(((byte)(248)))));
            this.txtUserID.HoverImage = null;
            this.txtUserID.IdleImage = null;
            this.txtUserID.Location = new System.Drawing.Point(64, 89);
            this.txtUserID.Margin = new System.Windows.Forms.Padding(4);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtUserID.PlaceholderFont = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.txtUserID.PlaceholderText = "Enter User ID";
            this.txtUserID.ReadOnlyColors.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.txtUserID.ReadOnlyColors.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.txtUserID.ReadOnlyColors.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.txtUserID.ReadOnlyColors.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.txtUserID.Size = new System.Drawing.Size(384, 52);
            this.txtUserID.TabIndex = 1;
            this.txtUserID.TextBoxType = SiticoneNetFrameworkUI.TextBoxType.Material;
            this.txtUserID.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(48)))), ((int)(((byte)(163)))));
            this.txtUserID.TextContent = "";
            this.txtUserID.TopLeftCornerRadius = 26;
            this.txtUserID.TopRightCornerRadius = 26;
            this.txtUserID.ValidationPattern = "";
            // 
            // siticoneImageButton1
            // 
            this.siticoneImageButton1.AnimationSpeed = 0.15F;
            this.siticoneImageButton1.BackColor = System.Drawing.Color.Transparent;
            this.siticoneImageButton1.BackgroundFillColor = System.Drawing.Color.Transparent;
            this.siticoneImageButton1.BadgeAnimationEnabled = true;
            this.siticoneImageButton1.BadgeAnimationSpeed = 0.15F;
            this.siticoneImageButton1.BadgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.siticoneImageButton1.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.siticoneImageButton1.BadgePosition = SiticoneNetFrameworkUI.BadgePositionExt.TopRight;
            this.siticoneImageButton1.BadgeTextColor = System.Drawing.Color.White;
            this.siticoneImageButton1.BadgeValue = 0;
            this.siticoneImageButton1.BorderColor = System.Drawing.Color.Transparent;
            this.siticoneImageButton1.BorderThickness = 2;
            this.siticoneImageButton1.CanBeep = true;
            this.siticoneImageButton1.CanShake = true;
            this.siticoneImageButton1.CornerRadiusBottomLeft = 65F;
            this.siticoneImageButton1.CornerRadiusBottomRight = 65F;
            this.siticoneImageButton1.CornerRadiusTopLeft = 65F;
            this.siticoneImageButton1.CornerRadiusTopRight = 65F;
            this.siticoneImageButton1.ImageDown = null;
            this.siticoneImageButton1.ImageHover = null;
            this.siticoneImageButton1.ImageNormal = ((System.Drawing.Image)(resources.GetObject("siticoneImageButton1.ImageNormal")));
            this.siticoneImageButton1.ImageSizing = SiticoneNetFrameworkUI.ImageSizingMode.Zoom;
            this.siticoneImageButton1.IsReadOnly = false;
            this.siticoneImageButton1.Location = new System.Drawing.Point(144, 15);
            this.siticoneImageButton1.MakeRadial = true;
            this.siticoneImageButton1.Margin = new System.Windows.Forms.Padding(4);
            this.siticoneImageButton1.Name = "siticoneImageButton1";
            this.siticoneImageButton1.PlaceholderImage = null;
            this.siticoneImageButton1.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.siticoneImageButton1.RippleEnabled = true;
            this.siticoneImageButton1.Size = new System.Drawing.Size(499, 133);
            this.siticoneImageButton1.SpringEffectEnabled = true;
            this.siticoneImageButton1.TabIndex = 9;
            this.siticoneImageButton1.Text = "siticoneImageButton1";
            this.siticoneImageButton1.TrackSystemTheme = false;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin.BadgeBackColor = System.Drawing.Color.Red;
            this.btnLogin.BadgeForeColor = System.Drawing.Color.White;
            this.btnLogin.BadgeRadius = 8;
            this.btnLogin.BadgeRightMargin = 10;
            this.btnLogin.BadgeValue = 0;
            this.btnLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnLogin.BorderColorEnd = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnLogin.BorderColorStart = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnLogin.BorderRadiusBottomLeft = 35;
            this.btnLogin.BorderRadiusBottomRight = 35;
            this.btnLogin.BorderRadiusTopLeft = 35;
            this.btnLogin.BorderRadiusTopRight = 35;
            this.btnLogin.BorderThickness = 1;
            this.btnLogin.ButtonColorEnd = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnLogin.ButtonColorStart = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnLogin.ButtonImage = null;
            this.btnLogin.CanBeep = false;
            this.btnLogin.CanShake = false;
            this.btnLogin.ClickSoundPath = null;
            this.btnLogin.DisabledOverlayOpacity = 0.5F;
            this.btnLogin.EnableBorderGradient = false;
            this.btnLogin.EnableClickSound = false;
            this.btnLogin.EnableFocusBorder = false;
            this.btnLogin.EnableHoverSound = false;
            this.btnLogin.EnablePressScale = false;
            this.btnLogin.EnableTextShadow = false;
            this.btnLogin.FocusBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.btnLogin.FocusBorderThickness = 2;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.HoverColor = System.Drawing.Color.Blue;
            this.btnLogin.HoverSoundPath = null;
            this.btnLogin.HoverTransitionSpeed = 0.08F;
            this.btnLogin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogin.ImageLeftMargin = 5;
            this.btnLogin.ImageRightMargin = 8;
            this.btnLogin.ImageSize = 24;
            this.btnLogin.IsReadOnly = false;
            this.btnLogin.Location = new System.Drawing.Point(99, 254);
            this.btnLogin.MakeRadial = false;
            this.btnLogin.Margin = new System.Windows.Forms.Padding(4);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.PressAnimationSpeed = 0.2F;
            this.btnLogin.PressDepth = 1;
            this.btnLogin.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnLogin.RippleExpandSpeedFactor = 0.05F;
            this.btnLogin.RippleFadeSpeedFactor = 0.03F;
            this.btnLogin.ShadowBlurFactor = 0.85F;
            this.btnLogin.ShadowColor = System.Drawing.Color.Blue;
            this.btnLogin.ShadowOffsetX = 5;
            this.btnLogin.ShadowOffsetY = 3;
            this.btnLogin.Size = new System.Drawing.Size(307, 74);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Login";
            this.btnLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLogin.TextPaddingBottom = 0;
            this.btnLogin.TextPaddingLeft = 0;
            this.btnLogin.TextPaddingRight = 0;
            this.btnLogin.TextPaddingTop = 0;
            this.btnLogin.TextShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLogin.TextShadowOffsetX = 1;
            this.btnLogin.TextShadowOffsetY = 1;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.txtPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtPassword.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtPassword.BottomLeftCornerRadius = 8;
            this.txtPassword.BottomRightCornerRadius = 8;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.txtPassword.FocusBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.txtPassword.FocusImage = null;
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtPassword.HoverBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(140)))), ((int)(((byte)(248)))));
            this.txtPassword.HoverImage = null;
            this.txtPassword.IdleImage = null;
            this.txtPassword.InputType = SiticoneNetFrameworkUI.AdvancedTextBoxInputType.Password;
            this.txtPassword.Location = new System.Drawing.Point(64, 177);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtPassword.PlaceholderFont = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.txtPassword.PlaceholderText = "Enter Password";
            this.txtPassword.ReadOnlyColors.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.txtPassword.ReadOnlyColors.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.txtPassword.ReadOnlyColors.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.txtPassword.ReadOnlyColors.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.txtPassword.Size = new System.Drawing.Size(384, 52);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.TextBoxType = SiticoneNetFrameworkUI.TextBoxType.Material;
            this.txtPassword.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtPassword.TextContent = "";
            this.txtPassword.TopLeftCornerRadius = 8;
            this.txtPassword.TopRightCornerRadius = 8;
            this.txtPassword.UseWaitCursor = true;
            this.txtPassword.ValidationEnabled = false;
            this.txtPassword.ValidationPattern = "";
            // 
            // siticoneAdvancedPanel1
            // 
            this.siticoneAdvancedPanel1.ActiveBackColor = System.Drawing.Color.Empty;
            this.siticoneAdvancedPanel1.ActiveBorderColor = System.Drawing.Color.Empty;
            this.siticoneAdvancedPanel1.AdvancedBorderStyle = SiticoneNetFrameworkUI.SiticoneAdvancedPanel.BorderStyleEx.Solid;
            this.siticoneAdvancedPanel1.AnimationDuration = 500;
            this.siticoneAdvancedPanel1.AnimationType = SiticoneNetFrameworkUI.SiticoneAdvancedPanel.AnimationTypeEx.Fade;
            this.siticoneAdvancedPanel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.siticoneAdvancedPanel1.BackgroundImageCustom = null;
            this.siticoneAdvancedPanel1.BackgroundImageOpacity = 1F;
            this.siticoneAdvancedPanel1.BackgroundImageSizeMode = SiticoneNetFrameworkUI.SiticoneAdvancedPanel.ImageSizeModeEx.Stretch;
            this.siticoneAdvancedPanel1.BackgroundOverlayColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.siticoneAdvancedPanel1.BorderColor = System.Drawing.Color.Blue;
            this.siticoneAdvancedPanel1.BorderDashPattern = null;
            this.siticoneAdvancedPanel1.BorderGlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.siticoneAdvancedPanel1.BorderGlowSize = 3F;
            this.siticoneAdvancedPanel1.BorderWidth = 1F;
            this.siticoneAdvancedPanel1.BottomLeftRadius = 10;
            this.siticoneAdvancedPanel1.BottomRightRadius = 10;
            this.siticoneAdvancedPanel1.ContentAlignmentCustom = System.Drawing.ContentAlignment.MiddleCenter;
            this.siticoneAdvancedPanel1.Controls.Add(this.siticoneLabel1);
            this.siticoneAdvancedPanel1.Controls.Add(this.btnLogin);
            this.siticoneAdvancedPanel1.Controls.Add(this.txtUserID);
            this.siticoneAdvancedPanel1.Controls.Add(this.txtPassword);
            this.siticoneAdvancedPanel1.CornerPadding = new System.Windows.Forms.Padding(5);
            this.siticoneAdvancedPanel1.DisabledBackColor = System.Drawing.Color.Empty;
            this.siticoneAdvancedPanel1.DisabledBorderColor = System.Drawing.Color.Empty;
            this.siticoneAdvancedPanel1.DoubleBorderSpacing = 2F;
            this.siticoneAdvancedPanel1.EasingType = SiticoneNetFrameworkUI.SiticoneAdvancedPanel.EasingTypeEx.Linear;
            this.siticoneAdvancedPanel1.EnableAnimation = false;
            this.siticoneAdvancedPanel1.EnableBackgroundImage = false;
            this.siticoneAdvancedPanel1.EnableBorderGlow = false;
            this.siticoneAdvancedPanel1.EnableDoubleBorder = false;
            this.siticoneAdvancedPanel1.EnableGradient = false;
            this.siticoneAdvancedPanel1.EnableInnerShadow = false;
            this.siticoneAdvancedPanel1.EnableShadow = true;
            this.siticoneAdvancedPanel1.EnableSmartPadding = true;
            this.siticoneAdvancedPanel1.EnableStateStyles = false;
            this.siticoneAdvancedPanel1.FlowDirectionCustom = System.Windows.Forms.FlowDirection.LeftToRight;
            this.siticoneAdvancedPanel1.GradientAngle = 90F;
            this.siticoneAdvancedPanel1.GradientEndColor = System.Drawing.Color.LightGray;
            this.siticoneAdvancedPanel1.GradientStartColor = System.Drawing.Color.White;
            this.siticoneAdvancedPanel1.GradientType = SiticoneNetFrameworkUI.SiticoneAdvancedPanel.GradientTypeEx.Linear;
            this.siticoneAdvancedPanel1.HoverBackColor = System.Drawing.Color.Empty;
            this.siticoneAdvancedPanel1.HoverBorderColor = System.Drawing.Color.Empty;
            this.siticoneAdvancedPanel1.InnerShadowColor = System.Drawing.Color.Black;
            this.siticoneAdvancedPanel1.InnerShadowDepth = 3;
            this.siticoneAdvancedPanel1.InnerShadowOpacity = 0.2F;
            this.siticoneAdvancedPanel1.Location = new System.Drawing.Point(144, 155);
            this.siticoneAdvancedPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.siticoneAdvancedPanel1.Name = "siticoneAdvancedPanel1";
            this.siticoneAdvancedPanel1.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.siticoneAdvancedPanel1.RadialGradientCenter = ((System.Drawing.PointF)(resources.GetObject("siticoneAdvancedPanel1.RadialGradientCenter")));
            this.siticoneAdvancedPanel1.RadialGradientRadius = 1F;
            this.siticoneAdvancedPanel1.ScaleRatio = 0.8F;
            this.siticoneAdvancedPanel1.SecondaryBorderColor = System.Drawing.Color.Blue;
            this.siticoneAdvancedPanel1.ShadowBlur = 10;
            this.siticoneAdvancedPanel1.ShadowColor = System.Drawing.Color.Black;
            this.siticoneAdvancedPanel1.ShadowDepth = 15;
            this.siticoneAdvancedPanel1.ShadowOffset = new System.Drawing.Point(2, 2);
            this.siticoneAdvancedPanel1.ShadowOpacity = 0.3F;
            this.siticoneAdvancedPanel1.Size = new System.Drawing.Size(499, 390);
            this.siticoneAdvancedPanel1.SlideDirection = new System.Drawing.Point(0, -30);
            this.siticoneAdvancedPanel1.TabIndex = 10;
            this.siticoneAdvancedPanel1.TopLeftRadius = 15;
            this.siticoneAdvancedPanel1.TopRightRadius = 15;
            // 
            // siticoneLabel1
            // 
            this.siticoneLabel1.BackColor = System.Drawing.Color.Transparent;
            this.siticoneLabel1.Font = new System.Drawing.Font("Palatino Linotype", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siticoneLabel1.ForeColor = System.Drawing.Color.Blue;
            this.siticoneLabel1.Location = new System.Drawing.Point(64, 7);
            this.siticoneLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.siticoneLabel1.Name = "siticoneLabel1";
            this.siticoneLabel1.Size = new System.Drawing.Size(384, 66);
            this.siticoneLabel1.TabIndex = 8;
            this.siticoneLabel1.Text = "Login";
            this.siticoneLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(787, 596);
            this.Controls.Add(this.siticoneImageButton1);
            this.Controls.Add(this.siticoneAdvancedPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Login";
            this.Text = "Login";
            this.siticoneAdvancedPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private SiticoneNetFrameworkUI.SiticoneTextBoxAdvanced txtUserID;
        private SiticoneNetFrameworkUI.SiticoneImageButton siticoneImageButton1;
        private SiticoneNetFrameworkUI.SiticoneButtonAdvanced btnLogin;
        private SiticoneNetFrameworkUI.SiticoneTextBoxAdvanced txtPassword;
        private SiticoneNetFrameworkUI.SiticoneAdvancedPanel siticoneAdvancedPanel1;
        private SiticoneNetFrameworkUI.SiticoneLabel siticoneLabel1;
    }
}

