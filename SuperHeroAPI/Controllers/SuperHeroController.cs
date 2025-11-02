using Microsoft.AspNetCore.Mvc;
using SuperHeroAPI.Models;

namespace SuperHeroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
        // In-memory list for demo purposes
        private static List<SuperHero> superHeroes = new List<SuperHero>
        {
            new SuperHero { Id = 1, Name = "Spider Man", FirstName = "Peter", LastName = "Parker", Place = "New York" },
            new SuperHero { Id = 2, Name = "Batman", FirstName = "Bruce", LastName = "Wayne", Place = "Gotham City" }
        };

        [HttpGet]
        public ActionResult<List<SuperHero>> GetAllHeroes()
        {
            return Ok(superHeroes);
        }

        [HttpGet("{id}")]
        public ActionResult<SuperHero> GetHeroById(int id)
        {
            var hero = superHeroes.FirstOrDefault(h => h.Id == id);
            if (hero == null)
                return NotFound(new { message = "SuperHero not found" });
            return Ok(hero);
        }

        [HttpPost]
        public ActionResult<List<SuperHero>> AddHero(SuperHero hero)
        {
            superHeroes.Add(hero);
            return Ok(superHeroes);
        }

        [HttpPut("{id}")]
        public ActionResult<List<SuperHero>> UpdateHero(int id, SuperHero updatedHero)
        {
            var hero = superHeroes.FirstOrDefault(h => h.Id == id);
            if (hero == null)
                return NotFound(new { message = "SuperHero not found" });

            hero.Name = updatedHero.Name;
            hero.FirstName = updatedHero.FirstName;
            hero.LastName = updatedHero.LastName;
            hero.Place = updatedHero.Place;

            return Ok(superHeroes);
        }

        [HttpDelete("{id}")]
        public ActionResult<List<SuperHero>> DeleteHero(int id)
        {
            var hero = superHeroes.FirstOrDefault(h => h.Id == id);
            if (hero == null)
                return NotFound(new { message = "SuperHero not found" });

            superHeroes.Remove(hero);
            return Ok(superHeroes);
        }
    }
}
