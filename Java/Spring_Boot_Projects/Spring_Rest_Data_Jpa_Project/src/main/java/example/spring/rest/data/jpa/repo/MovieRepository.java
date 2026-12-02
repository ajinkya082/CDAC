package example.spring.rest.data.jpa.repo;

import java.util.Collection;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;

import example.spring.rest.data.jpa.entity.Movie;
/*
 *Since the interface extends JpaRepository which is already a Managed Component
 *this interface also becomes a Managed Component and therefore @Repository is not required 
*/
public interface MovieRepository extends JpaRepository<Movie, Integer> {
	//Method for handling additional operations if any.
	Collection<Movie> findByGenre(String genre);
	//This method is used for fetching movies based upon their Genre
	@Query("select m from Movie m where  m.duration < :dur")
	Collection<Movie> findByDuration(@Param("dur")int duration);
	//Thid method is used ofr fetching movies with duration less than specific minutes.
}
