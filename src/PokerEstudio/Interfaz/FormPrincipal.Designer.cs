namespace PokerEstudio;

partial class FormPrincipal
{
    /// <summary>
    /// Variable requerida por el diseñador.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>
    /// Libera los recursos utilizados.
    /// </summary>
    /// <param name="disposing">true si se deben liberar los recursos administrados.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            imagenReferencia.Image?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Código generado por el Diseñador de Windows Forms

    /// <summary>
    /// Método requerido por el diseñador.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        ClientSize = new System.Drawing.Size(1180, 760);
        MinimumSize = new System.Drawing.Size(1100, 740);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Estudio de póker";
    }

    #endregion
}
