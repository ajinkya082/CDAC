package example.spring.rest.data.jpa.repo;

import org.springframework.data.jpa.repository.JpaRepository;

import example.spring.rest.data.jpa.entity.Movie;
/*
 *Since the interface extends JpaRepository which is already a Managed Component
 *this interface also becomes a Managed Component and therefore @Repository is not required 
*/
public interface MovieRepository extends JpaRepository<Movie, Integer> {
	//Method for handling additional operations if any.
}
