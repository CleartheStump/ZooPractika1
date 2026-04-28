using Microsoft.AspNetCore.Mvc;
using ZooProject.Models;
using System.Collections.Generic;
using System.Linq;

namespace ZooProject.Controllers
{
    public class AnimalsController : Controller
    {
        private static List<Animal> animals = new List<Animal>
        {
            new Animal
            {
                Id = 1,
                Name = "Лев",
                LatinName = "Panthera leo",
                Species = "Кошачьи",
                Description = "Лев — вид хищных млекопитающих, один из четырёх представителей рода пантер, относящегося к подсемейству больших кошек в семействе кошачьих. Является второй по величине живой кошкой после тигра.",
                Habitat = "Саванны и луга Африки",
                Diet = "Хищник (антилопы, зебры, буйволы)",
                Lifespan = 15,
                ImageUrl = "/images/lion.jpg",
                FunFact = "Львы спят до 20 часов в сутки!",
                IsEndangered = true
            },
            new Animal
            {
                Id = 2,
                Name = "Слон",
                LatinName = "Loxodonta africana",
                Species = "Слоновые",
                Description = "Африканский слон — крупнейшее наземное млекопитающее на Земле. Они известны своим умом, социальным поведением и отличной памятью.",
                Habitat = "Саванны, леса и пустыни Африки",
                Diet = "Травоядное (трава, листья, кора, фрукты)",
                Lifespan = 70,
                ImageUrl = "/images/elephant.jpg",
                FunFact = "Слоны могут различать человеческие языки и определять пол и возраст человека по голосу!",
                IsEndangered = true
            },
            new Animal
            {
                Id = 3,
                Name = "Жираф",
                LatinName = "Giraffa camelopardalis",
                Species = "Жирафовые",
                Description = "Жираф — самое высокое наземное животное на планете. Их длинная шея позволяет доставать листья с самых высоких деревьев.",
                Habitat = "Саванны Африки",
                Diet = "Травоядное (листья акации)",
                Lifespan = 25,
                ImageUrl = "/images/giraffe.jpg",
                FunFact = "Сердце жирафа весит около 11 кг!",
                IsEndangered = false
            },
            new Animal
            {
                Id = 4,
                Name = "Панда",
                LatinName = "Ailuropoda melanoleuca",
                Species = "Медвежьи",
                Description = "Большая панда — один из самых узнаваемых и редких видов животных. Они проводят до 14 часов в день за едой бамбука.",
                Habitat = "Горные леса Китая",
                Diet = "Травоядное (бамбук - 99% рациона)",
                Lifespan = 20,
                ImageUrl = "/images/panda.jpg",
                FunFact = "У панд есть шестой палец, который помогает им держать бамбук!",
                IsEndangered = true
            },
            new Animal
            {
                Id = 5,
                Name = "Кенгуру",
                LatinName = "Macropus",
                Species = "Кенгуровые",
                Description = "Кенгуру — символ Австралии. Они уникальны тем, что передвигаются большими прыжками на мощных задних лапах.",
                Habitat = "Австралия, Тасмания",
                Diet = "Травоядное (трава, листья)",
                Lifespan = 12,
                ImageUrl = "/images/kangaroo.jpg",
                FunFact = "Кенгуру не умеют двигаться назад!",
                IsEndangered = false
            },
            new Animal
            {
                Id = 6,
                Name = "Тигр",
                LatinName = "Panthera tigris",
                Species = "Кошачьи",
                Description = "Тигр — крупнейший представитель семейства кошачьих. Это один из самых величественных и сильных хищников в мире.",
                Habitat = "Леса Азии",
                Diet = "Хищник (олени, кабаны)",
                Lifespan = 15,
                ImageUrl = "/images/tiger.jpg",
                FunFact = "Полосы на шкуре каждого тигра уникальны, как отпечатки пальцев у человека!",
                IsEndangered = true
            },
            new Animal
            {
                Id = 7,
                Name = "Пингвин",
                LatinName = "Spheniscidae",
                Species = "Пингвиновые",
                Description = "Пингвины — нелетающие морские птицы, отлично приспособленные к жизни в холодном климате. Они прекрасные пловцы.",
                Habitat = "Антарктида, южное полушарие",
                Diet = "Рыба, криль, кальмары",
                Lifespan = 20,
                ImageUrl = "/images/penguin.jpg",
                FunFact = "Пингвины могут пить соленую воду, фильтруя соль через специальные железы!",
                IsEndangered = false
            },
            new Animal
            {
                Id = 8,
                Name = "Орангутан",
                LatinName = "Pongo",
                Species = "Гоминиды",
                Description = "Орангутаны — одни из самых умных приматов. Они используют инструменты и имеют сложную социальную структуру.",
                Habitat = "Тропические леса Борнео и Суматры",
                Diet = "Всеядное (фрукты, листья, насекомые)",
                Lifespan = 35,
                ImageUrl = "/images/orangutan.jpg",
                FunFact = "Орангутаны строят новое гнездо для сна каждый день!",
                IsEndangered = true
            },
            new Animal
            {
                Id = 9,
                Name = "Шимпанзе",
                LatinName = "Pan",
                Species = "Гоминиды",
                Description = "Шимпанзе — наши ближайшие ныне живущие родственники. Они обладают развитым интеллектом, умеют использовать палки и камни в качестве инструментов",
                Habitat = "Тропические леса и влажные саванны Центральной и Западной Африки",
                Diet = "Всеядное (фрукты, листья, орехи, насекомые, мелкие млекопитающие)",
                Lifespan = 40,
                ImageUrl = "/images/chimpanzee.jpg",
                FunFact = "Шимпанзе могут выучить до нескольких сотен жестов языка глухонемых и узнавать себя в зеркале",
                IsEndangered = true
            },
            new Animal
            {
                Id = 10,
                Name = "Розовый какаду",
                LatinName = "Eolophus roseicapilla",
                Species = "Какаду",
                Description = "Розовый какаду, также известный как гала, — попугай с ярким розово-серым оперением и забавным хохолком. Очень социальные, шумные и умные птицы",
                Habitat = "Открытые лесные массивы, саванны и городские парки Австралии",
                Diet = "Семена, орехи, ягоды, корешки, насекомые и их личинки",
                Lifespan = 40,
                ImageUrl = "/images/cockatoo.jpg",
                FunFact = "Розовые какаду могут дожить до 80 лет в неволе и способны имитировать не только речь, но и мелодии песен",
                IsEndangered = false
            },

            new Animal
            {
                Id = 11,
                Name = "Фламинго",
                LatinName = "Phoenicopterus",
                Species = "Фламинговые",
                Description = "Фламинго — крупные водоплавающие птицы с очень длинными ногами и шеей, известные своим ярким розовым оперением. Окрас зависит от каротиноидов, которые они получают с пищей.",
                Habitat = "Мелководные соленые и щелочные озера, лагуны и лиманы Африки, Южной Европы и Юго-Западной Азии",
                Diet = "Мелкие ракообразные, сине-зеленые водоросли, моллюски и насекомые",
                Lifespan = 40,
                ImageUrl = "/images/flamingo.jpg",
                FunFact = "Фламинго спят на одной ноге, чтобы минимизировать потерю тепла через конечности в холодной воде.",
                IsEndangered = false
            },

            new Animal
            {
                Id = 12,
                Name = "Крокодил",
                LatinName = "Crocodilia",
                Species = "Крокодиловые",
                Description = "Нильский крокодил — одно из крупнейших современных пресмыкающихся, опасный хищник с мощными челюстями и бронированным телом.",
                Habitat = "Пресноводные озера, реки, болота и мангровые заросли Африки к югу от Сахары и острова Мадагаскар",
                Diet = "Рыба, зебры, антилопы, птицы и другие животные",
                Lifespan = 70,
                ImageUrl = "/images/crocodile.jpg",
                FunFact = "Сила укуса нильского крокодила — одна из самых сильных в животном мире, достигает 1600 кг на см², но мышцы, открывающие пасть, очень слабы.",
                IsEndangered = false
            },

            new Animal
            {
                Id = 13,
                Name = "Кожистая черепаха",
                LatinName = "Dermochelys coriacea",
                Species = "Кожистые черепахи",
                Description = "Самая крупная из современных морских черепах. Вместо твердого панциря у нее толстый кожистый покров с продольными гребнями. Отличный ныряльщик и мигрант.",
                Habitat = "От умеренных до тропических вод Атлантического, Тихого и Индийского океанов, гнездится на песчаных пляжах тропиков",
                Diet = "Медузы, сифонофоры и другие студенистые беспозвоночные",
                Lifespan = 50,
                ImageUrl = "/images/leatherback_turtle.jpg",
                FunFact = "Кожистые черепахи могут нырять на глубину более 1200 метров и выдерживать температуру воды близкую к нулю благодаря уникальной терморегуляции.",
                IsEndangered = true
            },

            new Animal
            {
                Id = 14,
                Name = "Тюлень",
                LatinName = "Phoca vitulina",
                Species = "Настоящие тюлени",
                Description = "Обыкновенный тюлень — ластоногое млекопитающее с обтекаемым телом и короткими ластами. Отлично плавает и ныряет, на суше выглядит неуклюжим.",
                Habitat = "Прибрежные воды умеренных и холодных морей Северного полушария",
                Diet = "Рыба, кальмары, осьминоги, креветки и крабы",
                Lifespan = 30,
                ImageUrl = "/images/seal.jpg",
                FunFact = "Тюлени могут задерживать дыхание под водой до 30 минут, а во время сна их сердцебиение замедляется с 100 до 4-5 ударов в минуту.",
                IsEndangered = false
            },

            new Animal
            {
                Id = 15,
                Name = "Морской лев",
                LatinName = "Zalophus californianus",
                Species = "Ушастые тюлени",
                Description = "Калифорнийский морской лев — крупный представитель ушастых тюленей с отчетливыми наружными ушными раковинами. Очень умны, социальны и легко обучаемы.",
                Habitat = "Побережья и острова Тихого океана от Аляски до Мексики",
                Diet = "Кальмары, осьминоги, сельдь, лосось, анчоусы и скумбрия",
                Lifespan = 25,
                ImageUrl = "/images/sea_lion.jpg",
                FunFact = "Морские львы могут развивать скорость до 40 км/ч в воде, а на суше способны даже 'бегать' на четырех ластах, что делает их самыми проворными из ластоногих.",
                IsEndangered = false
            }
        };

        public IActionResult Index()
        {
            return View(animals);
        }

        public IActionResult Details(int id)
        {
            var animal = animals.FirstOrDefault(a => a.Id == id);
            if (animal == null)
            {
                return NotFound();
            }
            return View(animal);
        }
    }
}