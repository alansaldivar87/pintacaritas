namespace Pintacaritas.WebApi.Catalog;

public static class CatalogSeed
{
    public static readonly IReadOnlyList<string> Categories =
    [
        "Pinturas",
        "Brochas",
        "Kits",
        "Glitter",
        "Esponjas",
    ];

    public static readonly IReadOnlyList<Product> Products =
    [
        new("p-001", "Pintura Roja Neón",     "Base agua, lavable, hipoalergénica. 30ml.",     "Pinturas", 89.00m,  "MXN", "#EF4444", "🎨", 42),
        new("p-002", "Pintura Naranja Fuego", "Base agua, secado rápido. 30ml.",                "Pinturas", 89.00m,  "MXN", "#F97316", "🎨", 35),
        new("p-003", "Pintura Amarillo Sol",  "Pigmento intenso, cobertura total. 30ml.",       "Pinturas", 89.00m,  "MXN", "#FACC15", "🎨", 50),
        new("p-004", "Pintura Verde Selva",   "Color tropical, mezcla fácil. 30ml.",            "Pinturas", 89.00m,  "MXN", "#22C55E", "🎨", 28),
        new("p-005", "Pintura Azul Eléctrico","Color vibrante, ideal superhéroes. 30ml.",       "Pinturas", 89.00m,  "MXN", "#3B82F6", "🎨", 31),
        new("p-006", "Pintura Morado Mágico", "Tonalidad rica, base agua. 30ml.",               "Pinturas", 89.00m,  "MXN", "#A855F7", "🎨", 24),
        new("p-007", "Pintura Rosa Princesa", "Color suave, popular niñas. 30ml.",              "Pinturas", 89.00m,  "MXN", "#EC4899", "🎨", 47),
        new("p-008", "Pintura Negro Total",   "Para contornos y detalles. 30ml.",               "Pinturas", 99.00m,  "MXN", "#111827", "🖤", 60),
        new("p-009", "Pintura Blanco Nieve",  "Base perfecta para mezclas. 30ml.",              "Pinturas", 99.00m,  "MXN", "#F9FAFB", "⚪", 55),
        new("p-010", "Pintura Dorado Real",   "Pigmento metálico, brilla bajo luz. 25ml.",      "Pinturas", 149.00m, "MXN", "#EAB308", "✨", 18),
        new("p-011", "Pintura Plata Estelar", "Pigmento metálico fino. 25ml.",                  "Pinturas", 149.00m, "MXN", "#94A3B8", "✨", 22),

        new("b-001", "Brocha Plana #4",       "Cerdas sintéticas suaves, ideal bases.",         "Brochas", 75.00m,   "MXN", "#92400E", "🖌️", 40),
        new("b-002", "Brocha Redonda #2",     "Punta fina para detalles y líneas.",             "Brochas", 75.00m,   "MXN", "#92400E", "🖌️", 38),
        new("b-003", "Brocha Filbert #6",     "Forma oval, ideal mejillas.",                    "Brochas", 89.00m,   "MXN", "#92400E", "🖌️", 25),
        new("b-004", "Set 5 Brochas Pro",     "Kit profesional con estuche enrollable.",        "Brochas", 349.00m,  "MXN", "#7C2D12", "🎯", 14),

        new("k-001", "Kit Princesas",         "8 pinturas + 3 brochas + glitter + stencils.",   "Kits",    599.00m,  "MXN", "#EC4899", "👑", 12),
        new("k-002", "Kit Superhéroes",       "10 pinturas + 4 brochas + máscaras stencil.",    "Kits",    699.00m,  "MXN", "#3B82F6", "🦸", 9),
        new("k-003", "Kit Halloween",         "12 pinturas + brochas + sangre falsa + glitter.","Kits",    799.00m,  "MXN", "#7C2D12", "🎃", 7),
        new("k-004", "Kit Animales",          "8 pinturas + stencils gato/tigre/perrito.",      "Kits",    549.00m,  "MXN", "#22C55E", "🐯", 11),
        new("k-005", "Kit Iniciación",        "6 pinturas básicas + 2 brochas + manual.",       "Kits",    399.00m,  "MXN", "#F97316", "🎁", 20),

        new("g-001", "Glitter Cosmético Oro", "Frasco 15g, grado cosmético seguro piel.",       "Glitter", 99.00m,  "MXN", "#EAB308", "✨", 33),
        new("g-002", "Glitter Plateado",      "Frasco 15g, fino, larga duración.",              "Glitter", 99.00m,  "MXN", "#94A3B8", "✨", 29),
        new("g-003", "Glitter Multicolor",    "Frasco 15g, mezcla 7 colores.",                  "Glitter", 119.00m, "MXN", "#A855F7", "🌈", 24),
        new("g-004", "Glitter Gel Aplicador", "Tubo 20ml, fácil aplicación.",                   "Glitter", 79.00m,  "MXN", "#EC4899", "💎", 41),

        new("e-001", "Esponja Maquillaje x6", "Pack 6 esponjas redondas para difuminar.",       "Esponjas", 89.00m, "MXN", "#FDE68A", "🟡", 50),
        new("e-002", "Esponja Texturizada",   "Para efectos piel reptil / monstruo.",           "Esponjas", 59.00m, "MXN", "#A16207", "🦎", 35),
    ];
}
