package example.spring.rest.data.jpa.service;

import java.util.Collection;
import java.util.List;
import java.util.Optional;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;


import example.spring.rest.data.jpa.entity.Movie;
import example.spring.rest.data.jpa.repo.MovieRepository;
@Service
public class MovieService {
	@Autowired
	private MovieRepository movieRepo;
	
	public Collection<Movie> getAllMovies(){
//		List<Movie> allMovies= movieRepo.findAll();
//		return allMovies;
		return movieRepo.findAll();
	}
	
	public Movie getMovieById(Integer movieId) {
		/**
		 * //	 Optional<Movie> opRef=	movieRepo.findById(movieId);
 				return opRef;
		 */

		//Returns the Movie object present in Optional or else null
		return movieRepo.findById(movieId).orElse(null);
	}
	
	public void createMovie( Movie newMovie) {
		movieRepo.save(newMovie);
	}
	public void updateMovie(Movie updatedMovie) {
		movieRepo.save(updatedMovie);
	}
	public void deleteMovieById(Integer movieId) {
		movieRepo.deleteById(movieId);
	}
	
	public Collection<Movie> getMovieByGenre(String genre){
		return movieRepo.findByGenre(genre);
	}
	
	public Collection<Movie> getMovieByDuration(int duration){
		return movieRepo.findByDuration(duration);
	}
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
}
