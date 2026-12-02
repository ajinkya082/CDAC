package example.spring.rest.data.jpa.controller;

import java.util.Collection;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import example.spring.rest.data.jpa.entity.Movie;
import example.spring.rest.data.jpa.exception.MovieNotFoundException;
import example.spring.rest.data.jpa.service.MovieService;

@RestController
@RequestMapping("/movies") //Configuration base URL 
public class MovieController {
	//HTTP: GET, POST, PUT, PATCH, DELETE
	//   GET: /movies, POST: /movies, PUT: /movies, DELETE: /movies.
	@Autowired
	private  MovieService movieService;
	
	@GetMapping
	public Collection<Movie> getAllMovies(){
		return movieService.getAllMovies();
	}

	@GetMapping("/with-genre/{genre}")
	public Collection<Movie> getMovieByGenre(@PathVariable String genre){
		return movieService.getMovieByGenre(genre);
	}
	
	@GetMapping("/with-duration-less-than/{duration}")
	public Collection<Movie> getMovieByDuration(@PathVariable int duration){
		return movieService.getMovieByDuration(duration);
	}
	
//	@GetMapping("/{ID}")
//	public Movie getMovieById(@PathVariable("ID") Integer movieId) {
//		return movieService.getMovieById(movieId);
//	}
	
//	@GetMapping("/{ID}")
//	public Movie getMovieById(@PathVariable("ID") Integer movieId) {
//		Movie foundMovie= movieService.getMovieById(movieId);
//		System.out.println(foundMovie);
//		if(foundMovie==null) {
//			throw new MovieNotFoundException("Movie Not found with ID: " , movieId);
//		}
//		return foundMovie;
//	}
	
	@GetMapping("/{ID}")
	public ResponseEntity<Movie> getMovieById(@PathVariable("ID") Integer movieId) {
		Movie foundMovie= movieService.getMovieById(movieId);
		ResponseEntity<Movie> responeEntity= ResponseEntity.notFound().build();
		if(foundMovie!=null) {
			responeEntity=ResponseEntity.ok(foundMovie);
		}
		return responeEntity;
	}

	@PostMapping
	public void createMovie(@RequestBody Movie newMovie) {
		System.out.println("Movie recieved for creation : " + newMovie);
		movieService.createMovie(newMovie);
	}
	
	@PutMapping
	public void updateMovie(@RequestBody Movie updatedMovie) {
		System.out.println("Movie recieved for creation : " + updatedMovie);
		movieService.updateMovie(updatedMovie);
	}
	
	@DeleteMapping("/{movieId}")
	public void deleteMovieById(@PathVariable Integer movieId) {
		movieService.deleteMovieById(movieId);
	}
	
}
