using System;
using Xunit;

namespace LegendaLivre.Testes
{
    // Fato que aparece como ignorado quando LEGENDALIVRE_VIDEO_TESTE não aponta para um vídeo real.
    public sealed class FatoComVideoAttribute : FactAttribute
    {
        public FatoComVideoAttribute()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("LEGENDALIVRE_VIDEO_TESTE")))
                Skip = "Defina LEGENDALIVRE_VIDEO_TESTE com o caminho de um vídeo real";
        }
    }
}
