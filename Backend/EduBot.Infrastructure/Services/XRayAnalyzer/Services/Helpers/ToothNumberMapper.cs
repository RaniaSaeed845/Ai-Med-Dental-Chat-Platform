using EduBot.Application.DTOs.XRayAnalyzer.DTOs;
using System.Linq;

namespace EduBot.Domain.Services.XRayAnalyzer.Services.Helpers
{
    public static class ToothNumberMapper
    {
        // يحول رقم FDI (11..48) لـ Universal (1..32) إن أمكن
        public static int? FdiToUniversal(int fdi)
        {
            if (fdi >= 11 && fdi <= 18) return 19 - fdi;      // 11->8 ... 18->1
            if (fdi >= 21 && fdi <= 28) return fdi - 12;      // 21->9 ... 28->16
            if (fdi >= 31 && fdi <= 38) return 55 - fdi;      // 31->24 ... 38->17
            if (fdi >= 41 && fdi <= 48) return fdi - 16;      // 41->25 ... 48->32
            return null;
        }

        // محاولات سريعة لتحويل رقم جاء من الـ AI إلى رقم موجود ضمن correctedTeeth
        public static int? TryMapToCorrectedTeeth(int aiNumber, List<ToothDto> correctedTeeth)
        {
            if (aiNumber <= 0) return null;

            var ids = correctedTeeth.Select(t => t.ToothId).ToHashSet();

            // 1) نفس الرقم موجود بالفعل
            if (ids.Contains(aiNumber)) return aiNumber;

            // 2) احتمال إنه FDI
            var fromFdi = FdiToUniversal(aiNumber);
            if (fromFdi.HasValue && ids.Contains(fromFdi.Value)) return fromFdi.Value;

            // 3) محاولة انعكاس للفك العلوي (1..16 => 17 - n)
            if (aiNumber >= 1 && aiNumber <= 16)
            {
                var rev = 17 - aiNumber;
                if (ids.Contains(rev)) return rev;
            }

            // 4) محاولة انعكاس للفك السفلي (17..32 => 49 - n)
            if (aiNumber >= 17 && aiNumber <= 32)
            {
                var rev = 49 - aiNumber;
                if (ids.Contains(rev)) return rev;
            }

            // لا شيء مطابق
            return null;
        }
    }
}
