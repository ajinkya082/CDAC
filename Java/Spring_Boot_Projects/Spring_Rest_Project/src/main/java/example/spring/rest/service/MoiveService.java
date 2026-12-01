package example.spring.rest.service;

import java.util.Collection;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import example.spring.rest.dao.MovieDao;
import example.spring.rest.entity.Movie;

@Service //Marks this class as a Service 
public class MoiveService {
	@Autowired
	private MovieDao movieDao;
	public Collection<Movie> getAllMovie(){
		Collection<Movie> allMoives=movieDao.getAllMovies();
		allMoives.stream().forEach(movie->movie.setTitle(movie.getTitle().toUpperCase()));
		return allMoives;
	}
}
